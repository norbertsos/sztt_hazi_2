using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;

namespace Konyvklub.Core.Services;

public class RegistrationService(LibraryData data, IClock clock)
{
    public Registration Register(Member member, string eventId)
    {
        var ev = data.FindEvent(eventId) ?? throw new BusinessRuleException("Nincs ilyen esemény.");
        var club = data.FindClub(ev.ClubId)!;
        if (!club.IsMember(member.Id))
            throw new BusinessRuleException("Csak a saját klubod eseményére jelentkezhetsz.");

        var now = clock.Now();
        if (!ev.Active)
            throw new BusinessRuleException("Az esemény le van mondva.");
        if (ev.DateTime <= now)
            throw new BusinessRuleException("Az esemény már elkezdődött.");
        if (ev.Deadline < now)
            throw new BusinessRuleException("A jelentkezési határidő lejárt.");
        if (data.RegistrationsOf(ev.Id).Any(r => r.MemberId == member.Id))
            throw new BusinessRuleException("Erre az eseményre már jelentkeztél.");

        int confirmed = data.RegistrationsOf(ev.Id).Count(r => r.Status == RegistrationStatus.Confirmed);
        var status = confirmed < ev.MaxCapacity ? RegistrationStatus.Confirmed : RegistrationStatus.Waitlisted;
        var reg = new Registration(status) { Id = data.NewId("REG"), EventId = ev.Id, MemberId = member.Id, RegisteredAt = now };
        data.Registrations.Add(reg);
        return reg;
    }

    public Registration? Cancel(Member member, string registrationId)
    {
        var reg = data.FindRegistration(registrationId) ?? throw new BusinessRuleException("Nincs ilyen jelentkezés.");
        if (reg.MemberId != member.Id)
            throw new BusinessRuleException("Csak a saját jelentkezésedet mondhatod le.");
        if (reg.Status == RegistrationStatus.Cancelled)
            throw new BusinessRuleException("Ez a jelentkezés már le van mondva.");
        var ev = data.FindEvent(reg.EventId)!;
        if (clock.Now() > ev.Deadline)
            throw new BusinessRuleException("A jelentkezési határidő lejárt, már nem mondhatod le.");

        bool wasConfirmed = reg.Status == RegistrationStatus.Confirmed;
        reg.Cancel();
        if (!wasConfirmed || !ev.Active)
            return null;

        var next = data.RegistrationsOf(ev.Id)
            .Where(r => r.Status == RegistrationStatus.Waitlisted)
            .OrderBy(r => r.RegisteredAt)
            .ThenBy(r => r.Id, StringComparer.Ordinal)
            .FirstOrDefault();
        next?.Confirm();
        return next;
    }

    public List<Registration> OfMember(Member member) =>
        data.Registrations.Where(r => r.MemberId == member.Id)
            .OrderBy(r => data.FindEvent(r.EventId)?.DateTime)
            .ToList();

    public List<Registration> OfEvent(string eventId) =>
        data.RegistrationsOf(eventId).OrderBy(r => r.RegisteredAt).ThenBy(r => r.Id, StringComparer.Ordinal).ToList();

    public int WaitlistPosition(Registration reg)
    {
        if (reg.Status != RegistrationStatus.Waitlisted)
            return 0;
        var queue = OfEvent(reg.EventId).Where(r => r.Status == RegistrationStatus.Waitlisted).ToList();
        return queue.IndexOf(reg) + 1;
    }
}
