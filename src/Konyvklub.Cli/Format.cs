using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;

namespace Konyvklub.Cli;

public static class Format
{
    public static string Time(DateTime t) => t.ToString(ConsoleUi.DateTimeFormat);

    public static string Status(RegistrationStatus s) => s switch
    {
        RegistrationStatus.Confirmed => "elfogadott",
        RegistrationStatus.Waitlisted => "várólistás",
        _ => "lemondott",
    };

    public static string Club(LibraryData data, Club c) =>
        $"{c.Name} ({data.FindCategory(c.CategoryId)?.Name}, vezető: {data.FindMember(c.LeaderId)?.Name}, {c.MemberIds.Count} tag)"
        + (c.Active ? "" : " [inaktív]");

    public static string Event(LibraryData data, ClubEvent e) =>
        $"{Time(e.DateTime)} – {e.Title} | {data.FindBook(e.BookId)?.Title} | {data.FindClub(e.ClubId)?.Name} | {e.Location} | határidő: {Time(e.Deadline)}"
        + (e.Active ? "" : " [lemondva]");

    public static string Book(LibraryData data, Book b) =>
        $"{b.Title} – {b.Author} ({b.PublishedYear}, {data.FindCategory(b.CategoryId)?.Name}, ISBN {b.Isbn})" + (b.Active ? "" : " [inaktív]");
}
