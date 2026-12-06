using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;
using Konyvklub.Core.Services;

namespace Konyvklub.Tests;

public class TestClock(DateTime now) : IClock
{
    public DateTime Current { get; set; } = now;
    public DateTime Now() => Current;
}

public static class TestData
{
    public static readonly DateTime Now = new(2027, 1, 10, 10, 0, 0);

    public static LibraryData Create()
    {
        var data = new LibraryData();
        data.Categories.Add(new Category { Id = "CAT01", Name = "Sci-Fi" });
        data.Books.Add(new Book { Id = "B1", Title = "Dűne", Author = "Frank Herbert", Isbn = "9789630599999", PublishedYear = 1965, CategoryId = "CAT01" });
        data.Books.Add(new Book { Id = "B2", Title = "1984", Author = "George Orwell", Isbn = "9789630789123", PublishedYear = 1949, CategoryId = "CAT01", Active = false });
        data.Members.Add(new Member { Id = "L1", Name = "Vezető", Email = "l1@example.com", Role = MemberRole.ClubLeader });
        data.Members.Add(new Member { Id = "L2", Name = "Másik vezető", Email = "l2@example.com", Role = MemberRole.ClubLeader });
        foreach (var id in new[] { "M1", "M2", "M3", "X1" })
            data.Members.Add(new Member { Id = id, Name = id, Email = id + "@example.com" });
        data.Clubs.Add(new Club
        {
            Id = "C1", Name = "Sci-Fi kör", Description = "teszt", CategoryId = "CAT01", LeaderId = "L1",
            MemberIds = { "L1", "M1", "M2", "M3" },
        });
        data.Events.Add(NewEvent("E1", Now.AddDays(10), Now.AddDays(5), 1));
        return data;
    }

    public static ClubEvent NewEvent(string id, DateTime dateTime, DateTime deadline, int capacity = 5, string clubId = "C1", string bookId = "B1") => new()
    {
        Id = id, ClubId = clubId, BookId = bookId, Title = id + " est", Location = "Könyvtár",
        DateTime = dateTime, Deadline = deadline, MaxCapacity = capacity,
    };

    public static Member M(LibraryData data, string id) => data.FindMember(id)!;

    public static NewEvent Event(DateTime dateTime, DateTime deadline, int capacity = 5, string clubId = "C1", string bookId = "B1") =>
        new(clubId, bookId, "Új esemény", dateTime, "Könyvtár", capacity, deadline);

    public static void Fails(Action action, string message)
    {
        var ex = Assert.Throws<BusinessRuleException>(action);
        Assert.Contains(message, ex.Message);
    }
}
