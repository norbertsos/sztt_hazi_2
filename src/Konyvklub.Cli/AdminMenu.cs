using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;
using Konyvklub.Core.Services;

namespace Konyvklub.Cli;

public class AdminMenu(ConsoleUi ui, LibraryData data, BookService books, StatisticsService statistics)
{
    private static readonly string[] Items =
    {
        "Könyvek listája",
        "Könyv felvétele",
        "Könyv módosítása",
        "Könyv inaktiválása",
        "Kategóriák",
        "Legaktívabb klubok",
        "Toplistás könyvek",
    };

    public void Run()
    {
        while (true)
        {
            int choice = ui.Menu("Adminisztrátor menü", Items, "Kijelentkezés");
            if (choice == 0) return;
            try
            {
                switch (choice)
                {
                    case 1: ui.List("Könyvek", books.All(), b => Format.Book(data, b)); break;
                    case 2: AddBook(); break;
                    case 3: UpdateBook(); break;
                    case 4: DeactivateBook(); break;
                    case 5: ui.List("Kategóriák", books.Categories(), c => c.Name + (c.Active ? "" : " [inaktív]")); break;
                    case 6: MostActiveClubs(); break;
                    case 7: TopBooks(); break;
                }
            }
            catch (BusinessRuleException ex)
            {
                ui.Error(ex.Message);
            }
        }
    }

    private BookInput? ReadBook(Book? current)
    {
        if (current is not null)
            ui.Info($"Jelenlegi adatok: {Format.Book(data, current)}");
        string title = ui.ReadText("Cím");
        string author = ui.ReadText("Szerző");
        string isbn = ui.ReadText("ISBN");
        int year = ui.ReadInt("Kiadási év", 1, 9999);
        var categories = books.Categories().Where(c => c.Active || c.Id == current?.CategoryId).ToList();
        var category = ui.Pick("Kategória", categories, c => c.Name);
        return category is null ? null : new BookInput(title, author, isbn, year, category.Id);
    }

    private void AddBook()
    {
        ui.Title("Új könyv");
        var input = ReadBook(null);
        if (input is null) return;
        var book = books.Add(input);
        ui.Info($"A könyv felvéve: {book.Title} ({book.Id})");
    }

    private void UpdateBook()
    {
        var book = ui.Pick("Melyik könyvet módosítod?", books.All(), b => Format.Book(data, b));
        if (book is null) return;
        var input = ReadBook(book);
        if (input is null) return;
        books.Update(book.Id, input);
        ui.Info("A könyv adatai módosítva.");
    }

    private void DeactivateBook()
    {
        var book = ui.Pick("Melyik könyvet inaktiválod?", books.All().Where(b => b.Active).ToList(), b => Format.Book(data, b));
        if (book is null || !ui.Confirm($"Biztosan inaktiválod: {book.Title}?")) return;
        books.Deactivate(book.Id);
        ui.Info("A könyv inaktív lett.");
    }

    private (DateOnly From, DateOnly To) ReadPeriod()
    {
        var from = ui.ReadDate("Kezdő dátum");
        var to = ui.ReadDate("Záró dátum");
        return (from, to);
    }

    private void MostActiveClubs()
    {
        ui.Title("Legaktívabb klubok");
        var (from, to) = ReadPeriod();
        var list = statistics.MostActiveClubs(from, to);
        if (list.Count == 0)
        {
            ui.Info("Az időszakban nem volt megtartott esemény.");
            return;
        }
        int n = 1;
        foreach (var s in list)
            ui.Info($"{n++}. {s.ClubName}: {s.ConfirmedCount} elfogadott jelentkezés");
    }

    private void TopBooks()
    {
        ui.Title("Toplistás könyvek");
        var (from, to) = ReadPeriod();
        var list = statistics.TopBooks(from, to);
        if (list.Count == 0)
        {
            ui.Info("Az időszakban nem volt értékelés.");
            return;
        }
        int n = 1;
        foreach (var s in list)
            ui.Info($"{n++}. {s.Title}: {s.Average:0.00} átlag, {s.Count} értékelés");
    }
}
