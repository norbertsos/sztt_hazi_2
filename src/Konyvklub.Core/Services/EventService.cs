using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;

namespace Konyvklub.Core.Services;

public class EventService(LibraryData data, IClock clock)
{
    public List<ClubEvent> Search(Member member, EventFilter filter)
    {
        var now = clock.Now();
        var myClubs = data.Clubs.Where(c => c.IsMember(member.Id)).Select(c => c.Id).ToHashSet();
        return data.Events
            .Where(e => myClubs.Contains(e.ClubId) && e.IsOpen(now))
            .Where(e => filter.ClubId is null || e.ClubId == filter.ClubId)
            .Where(e => filter.BookId is null || e.BookId == filter.BookId)
            .Where(e => filter.From is null || DateOnly.FromDateTime(e.DateTime) >= filter.From)
            .Where(e => filter.To is null || DateOnly.FromDateTime(e.DateTime) <= filter.To)
            .OrderBy(e => e.DateTime)
            .ToList();
    }

    public ClubEvent Create(Member leader, NewEvent input)
    {
        var club = data.FindClub(input.ClubId) ?? throw new BusinessRuleException("Nincs ilyen klub.");
        if (club.LeaderId != leader.Id)
            throw new BusinessRuleException("Csak a saját klubodban hozhatsz létre eseményt.");
        if (!club.Active)
            throw new BusinessRuleException("Inaktív klubban nem hozható létre esemény.");
        var book = data.FindBook(input.BookId) ?? throw new BusinessRuleException("Nincs ilyen könyv.");
        if (!book.Active)
            throw new BusinessRuleException("Inaktív könyvhöz nem hozható létre esemény.");
        string title = Guard.Text(input.Title, "megnevezés");
        string location = Guard.Text(input.Location, "helyszín");

        var now = clock.Now();
        if (input.DateTime < now)
            throw new BusinessRuleException("Az esemény időpontja nem lehet a múltban.");
        if (input.Deadline >= input.DateTime)
            throw new BusinessRuleException("A jelentkezési határidőnek az esemény előtt kell lennie.");
        if (input.Deadline < now)
            throw new BusinessRuleException("A jelentkezési határidő már lejárt.");
        if (input.MaxCapacity < 1)
            throw new BusinessRuleException("A maximális létszám legalább 1 legyen.");

        var ev = new ClubEvent
        {
            Id = data.NewId("E"),
            ClubId = club.Id,
            BookId = book.Id,
            Title = title,
            DateTime = input.DateTime,
            Location = location,
            MaxCapacity = input.MaxCapacity,
            Deadline = input.Deadline,
        };
        data.Events.Add(ev);
        return ev;
    }

    public void Cancel(Member leader, string eventId)
    {
        var ev = data.FindEvent(eventId) ?? throw new BusinessRuleException("Nincs ilyen esemény.");
        var club = data.FindClub(ev.ClubId)!;
        if (club.LeaderId != leader.Id)
            throw new BusinessRuleException("Csak a saját klubod eseményét mondhatod le.");
        if (!ev.Active)
            throw new BusinessRuleException("Az esemény már le van mondva.");
        ev.Cancel();
    }

    public List<ClubEvent> OfClub(Member leader, string clubId)
    {
        var club = data.FindClub(clubId) ?? throw new BusinessRuleException("Nincs ilyen klub.");
        if (club.LeaderId != leader.Id)
            throw new BusinessRuleException("Csak a saját klubod eseményeit nézheted meg.");
        return data.Events.Where(e => e.ClubId == clubId).OrderBy(e => e.DateTime).ToList();
    }

    public int FreePlaces(ClubEvent ev)
    {
        int confirmed = data.RegistrationsOf(ev.Id).Count(r => r.Status == RegistrationStatus.Confirmed);
        return Math.Max(0, ev.MaxCapacity - confirmed);
    }
}
