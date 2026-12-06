using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;
using Konyvklub.Core.Services;

namespace Konyvklub.Cli;

public class LeaderMenu(ConsoleUi ui, LibraryData data, ClubService clubs, EventService events,
    RegistrationService registrations, BookService books)
{
    private static readonly string[] Items =
    {
        "Saját klubjaim",
        "Klub létrehozása",
        "Klub inaktiválása",
        "Esemény létrehozása",
        "Események és jelentkezések",
        "Esemény lemondása",
    };

    public void Run(Member leader)
    {
        while (true)
        {
            int choice = ui.Menu($"Klubvezető menü – {leader.Name}", Items, "Kijelentkezés");
            if (choice == 0) return;
            try
            {
                switch (choice)
                {
                    case 1: ui.List("Saját klubjaim", clubs.ClubsLedBy(leader), c => Format.Club(data, c)); break;
                    case 2: CreateClub(leader); break;
                    case 3: DeactivateClub(leader); break;
                    case 4: CreateEvent(leader); break;
                    case 5: ShowEvents(leader); break;
                    case 6: CancelEvent(leader); break;
                }
            }
            catch (BusinessRuleException ex)
            {
                ui.Error(ex.Message);
            }
        }
    }

    private void CreateClub(Member leader)
    {
        ui.Title("Új klub");
        string name = ui.ReadText("Név");
        string description = ui.ReadText("Leírás");
        var category = ui.Pick("Fő kategória", books.Categories().Where(c => c.Active).ToList(), c => c.Name);
        if (category is null) return;
        var club = clubs.Create(leader, name, description, category.Id);
        ui.Info($"A klub létrejött: {club.Name} ({club.Id})");
    }

    private void DeactivateClub(Member leader)
    {
        var club = ui.Pick("Melyik klubot inaktiválod?", clubs.ClubsLedBy(leader).Where(c => c.Active).ToList(), c => Format.Club(data, c));
        if (club is null || !ui.Confirm($"Biztosan inaktiválod: {club.Name}?")) return;
        clubs.Deactivate(leader, club.Id);
        ui.Info("A klub inaktív lett.");
    }

    private void CreateEvent(Member leader)
    {
        var club = ui.Pick("Melyik klubban?", clubs.ClubsLedBy(leader).Where(c => c.Active).ToList(), c => c.Name);
        if (club is null) return;
        var book = ui.Pick("Melyik könyvről?", books.All().Where(b => b.Active).ToList(), b => Format.Book(data, b));
        if (book is null) return;
        string title = ui.ReadText("Megnevezés");
        var dateTime = ui.ReadDateTime("Időpont");
        string location = ui.ReadText("Helyszín vagy online link");
        int max = ui.ReadInt("Maximális létszám", 1, 10000);
        var deadline = ui.ReadDateTime("Jelentkezési határidő");
        var ev = events.Create(leader, new NewEvent(club.Id, book.Id, title, dateTime, location, max, deadline));
        ui.Info($"Az esemény létrejött: {ev.Title} ({ev.Id})");
    }

    private void ShowEvents(Member leader)
    {
        var club = ui.Pick("Melyik klub?", clubs.ClubsLedBy(leader), c => Format.Club(data, c));
        if (club is null) return;
        var list = events.OfClub(leader, club.Id);
        ui.Title($"{club.Name} eseményei");
        if (list.Count == 0) ui.Info("Nincs esemény.");
        foreach (var e in list)
        {
            ui.Info($"{Format.Event(data, e)} | {e.MaxCapacity - events.FreePlaces(e)}/{e.MaxCapacity} fő");
            int n = 1;
            foreach (var r in registrations.OfEvent(e.Id))
                ui.Info($"   {n++}. {data.FindMember(r.MemberId)?.Name} – {Format.Status(r.Status)} ({Format.Time(r.RegisteredAt)})");
        }
    }

    private void CancelEvent(Member leader)
    {
        var list = clubs.ClubsLedBy(leader).SelectMany(c => events.OfClub(leader, c.Id)).Where(e => e.Active).OrderBy(e => e.DateTime).ToList();
        var ev = ui.Pick("Melyik eseményt mondod le?", list, e => Format.Event(data, e));
        if (ev is null || !ui.Confirm($"Biztosan lemondod: {ev.Title}?")) return;
        events.Cancel(leader, ev.Id);
        ui.Info("Az esemény lemondva.");
    }
}
