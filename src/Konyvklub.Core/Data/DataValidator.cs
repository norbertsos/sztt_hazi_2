using Konyvklub.Core.Domain;

namespace Konyvklub.Core.Data;

public class DataValidator
{
    public List<string> Check(LibraryData data)
    {
        var e = new List<string>();

        Unique(data.Categories, x => x.Id, "categories", e);
        Unique(data.Books, x => x.Id, "books", e);
        Unique(data.Members, x => x.Id, "members", e);
        Unique(data.Clubs, x => x.Id, "clubs", e);
        Unique(data.Events, x => x.Id, "events", e);
        Unique(data.Registrations, x => x.Id, "registrations", e);
        Unique(data.Reviews, x => x.Id, "reviews", e);

        var categories = data.Categories.Select(x => x.Id).ToHashSet();
        var books = data.Books.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());
        var members = data.Members.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());
        var clubs = data.Clubs.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());
        var events = data.Events.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());
        var clubMembers = clubs.ToDictionary(kv => kv.Key, kv => kv.Value.MemberIds.ToHashSet());

        foreach (var b in data.Books)
            if (!categories.Contains(b.CategoryId)) e.Add($"books[{b.Id}]: nem létező kategória: {b.CategoryId}");

        foreach (var c in data.Clubs)
        {
            if (!categories.Contains(c.CategoryId)) e.Add($"clubs[{c.Id}]: nem létező kategória: {c.CategoryId}");
            if (!members.TryGetValue(c.LeaderId, out var leader)) e.Add($"clubs[{c.Id}]: nem létező vezető: {c.LeaderId}");
            else if (!leader.IsLeader()) e.Add($"clubs[{c.Id}]: a vezető ({c.LeaderId}) nem club_leader szerepű");
            if (!c.MemberIds.Contains(c.LeaderId)) e.Add($"clubs[{c.Id}]: a vezető nincs a tagok között");
            foreach (var id in c.MemberIds.Where(id => !members.ContainsKey(id)))
                e.Add($"clubs[{c.Id}]: nem létező tag: {id}");
            foreach (var id in c.MemberIds.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key))
                e.Add($"clubs[{c.Id}]: a(z) {id} tag többször szerepel");
        }

        foreach (var ev in data.Events)
        {
            if (!clubs.ContainsKey(ev.ClubId)) e.Add($"events[{ev.Id}]: nem létező klub: {ev.ClubId}");
            if (!books.ContainsKey(ev.BookId)) e.Add($"events[{ev.Id}]: nem létező könyv: {ev.BookId}");
            if (ev.MaxCapacity < 1) e.Add($"events[{ev.Id}]: a maxCapacity legalább 1 legyen");
            if (ev.Deadline >= ev.DateTime) e.Add($"events[{ev.Id}]: a deadline nem előzi meg az esemény időpontját");
        }

        foreach (var r in data.Registrations)
        {
            bool eventOk = events.TryGetValue(r.EventId, out var ev);
            if (!eventOk) e.Add($"registrations[{r.Id}]: nem létező esemény: {r.EventId}");
            if (!members.ContainsKey(r.MemberId)) e.Add($"registrations[{r.Id}]: nem létező tag: {r.MemberId}");
            else if (eventOk && clubMembers.TryGetValue(ev!.ClubId, out var memberSet) && !memberSet.Contains(r.MemberId))
                e.Add($"registrations[{r.Id}]: a(z) {r.MemberId} tag nem tagja a(z) {ev.ClubId} klubnak");
        }
        foreach (var g in data.Registrations.GroupBy(r => (r.EventId, r.MemberId)).Where(g => g.Count() > 1))
            e.Add($"registrations: a(z) {g.Key.MemberId} tag többször jelentkezett a(z) {g.Key.EventId} eseményre");
        foreach (var g in data.Registrations.Where(r => r.Status == RegistrationStatus.Confirmed).GroupBy(r => r.EventId))
            if (events.TryGetValue(g.Key, out var ev) && g.Count() > ev.MaxCapacity)
                e.Add($"events[{ev.Id}]: több elfogadott jelentkezés ({g.Count()}), mint a maximális létszám ({ev.MaxCapacity})");

        foreach (var r in data.Reviews)
        {
            if (!books.ContainsKey(r.BookId)) e.Add($"reviews[{r.Id}]: nem létező könyv: {r.BookId}");
            if (!members.ContainsKey(r.MemberId)) e.Add($"reviews[{r.Id}]: nem létező tag: {r.MemberId}");
            if (r.Rating < 1 || r.Rating > 10) e.Add($"reviews[{r.Id}]: az értékelés 1 és 10 között lehet (most: {r.Rating})");
        }
        foreach (var g in data.Reviews.GroupBy(r => (r.BookId, r.MemberId)).Where(g => g.Count() > 1))
            e.Add($"reviews: a(z) {g.Key.MemberId} tag többször értékelte a(z) {g.Key.BookId} könyvet");

        return e;
    }

    private static void Unique<T>(IEnumerable<T> items, Func<T, string> id, string name, List<string> errors)
    {
        foreach (var g in items.GroupBy(id).Where(g => g.Count() > 1))
            errors.Add($"{name}: ismétlődő azonosító: {g.Key}");
    }
}
