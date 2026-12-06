using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;
using Konyvklub.Core.Services;

namespace Konyvklub.Cli;

public class MemberMenu(ConsoleUi ui, LibraryData data, ClubService clubs, EventService events,
    RegistrationService registrations, ReviewService reviews, BookService books)
{
    private static readonly string[] Items =
    {
        "Klubok böngészése",
        "Csatlakozás klubhoz",
        "Események keresése és jelentkezés",
        "Saját jelentkezések és értékelések",
        "Jelentkezés lemondása",
        "Könyvek és értékelések",
        "Könyv értékelése",
    };

    public void Run(Member member)
    {
        while (true)
        {
            int choice = ui.Menu($"Tag menü – {member.Name}", Items, "Kijelentkezés");
            if (choice == 0) return;
            try
            {
                switch (choice)
                {
                    case 1: BrowseClubs(member); break;
                    case 2: JoinClub(member); break;
                    case 3: SearchAndRegister(member); break;
                    case 4: ShowMine(member); break;
                    case 5: CancelRegistration(member); break;
                    case 6: ShowBooks(); break;
                    case 7: RateBook(member); break;
                }
            }
            catch (BusinessRuleException ex)
            {
                ui.Error(ex.Message);
            }
        }
    }

    private void BrowseClubs(Member member) =>
        ui.List("Aktív klubok", clubs.ActiveClubs(),
            c => Format.Club(data, c) + (c.IsMember(member.Id) ? " – tag vagy" : "") + Environment.NewLine + "   " + c.Description);

    private void JoinClub(Member member)
    {
        var club = ui.Pick("Melyik klubhoz csatlakozol?", clubs.ActiveClubs().Where(c => !c.IsMember(member.Id)).ToList(), c => Format.Club(data, c));
        if (club is null) return;
        clubs.Join(member, club.Id);
        ui.Info($"Csatlakoztál: {club.Name}");
    }

    private void SearchAndRegister(Member member)
    {
        ui.Title("Események keresése");
        var myClubs = clubs.ClubsOf(member);
        string? clubId = null;
        if (myClubs.Count > 1 && ui.Confirm("Szűrsz klubra?"))
            clubId = ui.Pick("Klub", myClubs, c => c.Name)?.Id;
        string? bookId = null;
        if (ui.Confirm("Szűrsz könyvre?"))
            bookId = ui.Pick("Könyv", books.All(), b => b.Title)?.Id;
        var from = ui.ReadOptionalDate("Dátumtól");
        var to = ui.ReadOptionalDate("Dátumig");

        var found = events.Search(member, new EventFilter(clubId, bookId, from, to));
        var ev = ui.Pick("Találatok (válassz, ha jelentkeznél)", found, e => $"{Format.Event(data, e)} | szabad hely: {events.FreePlaces(e)}");
        if (ev is null) return;

        var reg = registrations.Register(member, ev.Id);
        if (reg.Status == RegistrationStatus.Confirmed)
            ui.Info($"Sikeres jelentkezés: {ev.Title} (elfogadott).");
        else
            ui.Info($"Az esemény betelt, várólistára kerültél ({registrations.WaitlistPosition(reg)}. hely).");
    }

    private void ShowMine(Member member)
    {
        ui.List("Jelentkezéseim", registrations.OfMember(member), r =>
        {
            var e = data.FindEvent(r.EventId)!;
            string place = r.Status == RegistrationStatus.Waitlisted ? $" ({registrations.WaitlistPosition(r)}. a várólistán)" : "";
            return $"{Format.Event(data, e)} | {Format.Status(r.Status)}{place}";
        });
        ui.List("Értékeléseim", reviews.OfMember(member),
            r => $"{data.FindBook(r.BookId)?.Title}: {r.Rating}/10 – {r.Comment} ({Format.Time(r.Timestamp)})");
    }

    private void CancelRegistration(Member member)
    {
        var active = registrations.OfMember(member).Where(r => r.Status != RegistrationStatus.Cancelled).ToList();
        var reg = ui.Pick("Melyik jelentkezést mondod le?", active,
            r => $"{Format.Event(data, data.FindEvent(r.EventId)!)} | {Format.Status(r.Status)}");
        if (reg is null) return;
        var promoted = registrations.Cancel(member, reg.Id);
        ui.Info("A jelentkezés lemondva.");
        if (promoted is not null)
            ui.Info($"A felszabadult helyet {data.FindMember(promoted.MemberId)?.Name} kapta meg a várólistáról.");
    }

    private void ShowBooks()
    {
        var book = ui.Pick("Könyvek (válassz az értékelésekhez)", books.All(), b =>
        {
            double? avg = reviews.Average(b.Id);
            return Format.Book(data, b) + (avg is null ? " | nincs értékelés" : $" | átlag: {avg:0.0}");
        });
        if (book is null) return;
        ui.List($"{book.Title} értékelései", reviews.OfBook(book.Id),
            r => $"{r.Rating}/10 – {data.FindMember(r.MemberId)?.Name}: {r.Comment} ({Format.Time(r.Timestamp)})");
    }

    private void RateBook(Member member)
    {
        var book = ui.Pick("Melyik könyvet értékeled?", books.All(), b => Format.Book(data, b));
        if (book is null) return;
        int rating = ui.ReadInt("Pontszám", 1, 10);
        string comment = ui.ReadText("Vélemény", optional: true);
        bool existed = reviews.OfBook(book.Id).Any(r => r.MemberId == member.Id);
        reviews.Rate(member, book.Id, rating, comment);
        ui.Info(existed ? "Az értékelésed frissítve." : "Értékelés mentve.");
    }
}
