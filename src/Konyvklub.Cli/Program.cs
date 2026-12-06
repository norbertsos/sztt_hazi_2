using System.Text;
using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;
using Konyvklub.Core.Services;

namespace Konyvklub.Cli;

public static class Program
{
    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (Console.IsInputRedirected)
            Console.InputEncoding = Encoding.UTF8;
        return Run(args, Console.In, Console.Out, new SystemClock());
    }

    public static int Run(string[] args, TextReader input, TextWriter output, IClock clock)
    {
        string path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "data.json");
        var ui = new ConsoleUi(input, output);
        try
        {
            LibraryData data;
            try
            {
                data = new JsonDataLoader().Load(path);
            }
            catch (DataLoadException ex)
            {
                output.WriteLine($"Nem sikerült betölteni az adatokat ({path}).");
                foreach (var e in ex.Errors)
                    output.WriteLine($" - {e}");
                return 1;
            }
            output.WriteLine($"Adatok betöltve: {data.Clubs.Count} klub, {data.Members.Count} tag, {data.Books.Count} könyv, {data.Events.Count} esemény.");

            var clubs = new ClubService(data);
            var events = new EventService(data, clock);
            var registrations = new RegistrationService(data, clock);
            var reviews = new ReviewService(data, clock);
            var books = new BookService(data, clock);
            var statistics = new StatisticsService(data);

            var memberMenu = new MemberMenu(ui, data, clubs, events, registrations, reviews, books);
            var leaderMenu = new LeaderMenu(ui, data, clubs, events, registrations, books);
            var adminMenu = new AdminMenu(ui, data, books, statistics);

            while (true)
            {
                int role = ui.Menu("Könyvklub – szerepkör választása", new[] { "Tag", "Klubvezető", "Adminisztrátor" }, "Kilépés");
                switch (role)
                {
                    case 0:
                        return 0;
                    case 1:
                        var member = ui.Pick("Ki vagy?", data.Members.OrderBy(m => m.Name).ToList(), m => $"{m.Name} ({m.Email})");
                        if (member is not null) memberMenu.Run(member);
                        break;
                    case 2:
                        var leaders = data.Members.Where(m => m.IsLeader()).OrderBy(m => m.Name).ToList();
                        var leader = ui.Pick("Ki vagy?", leaders, m => $"{m.Name} ({m.Email})");
                        if (leader is not null) leaderMenu.Run(leader);
                        break;
                    case 3:
                        adminMenu.Run();
                        break;
                }
            }
        }
        catch (EndOfInputException)
        {
            output.WriteLine();
            return 0;
        }
        catch (Exception ex)
        {
            output.WriteLine($"Váratlan hiba: {ex.Message}");
            return 2;
        }
    }
}
