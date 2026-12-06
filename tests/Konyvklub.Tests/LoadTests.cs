using System.Diagnostics;
using System.Text;
using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;
using Konyvklub.Core.Services;
using Xunit.Abstractions;

namespace Konyvklub.Tests;

[Trait("Category", "Load")]
public class LoadTests(ITestOutputHelper output)
{
    private const int Clubs = 100, MembersPerClub = 50, Events = 10_000, RegsPerEvent = 10, Reviews = 20_000;
    private static readonly DateTime Now = new(2027, 1, 1, 12, 0, 0);

    [Fact]
    public void NagyAdatmennyiseg()
    {
        string json = BuildJson();
        output.WriteLine($"JSON mérete: {json.Length / 1024 / 1024} MB");

        var sw = Stopwatch.StartNew();
        var data = new JsonDataLoader().LoadFromString(json);
        long load = sw.ElapsedMilliseconds;

        Assert.Equal(Events, data.Events.Count);
        Assert.Equal(Events * RegsPerEvent, data.Registrations.Count);

        var member = data.FindMember("M00001")!;
        var events = new EventService(data, new TestClock(Now));
        var stats = new StatisticsService(data);
        var from = new DateOnly(2027, 1, 1);
        var to = new DateOnly(2027, 12, 31);

        long search = Measure(() => events.Search(member, new EventFilter()));
        long clubs = Measure(() => stats.MostActiveClubs(from, to));
        long books = Measure(() => stats.TopBooks(from, to));
        long register = Measure(() =>
            new RegistrationService(data, new TestClock(Now)).Register(member, events.Search(member, new EventFilter())[0].Id));

        output.WriteLine($"Betöltés: {load} ms, keresés: {search} ms, klubstatisztika: {clubs} ms, könyvstatisztika: {books} ms, jelentkezés: {register} ms");
        Assert.True(load < 3000, $"Betöltés: {load} ms");
        Assert.True(search < 200, $"Keresés: {search} ms");
        Assert.True(clubs < 200, $"Klubstatisztika: {clubs} ms");
        Assert.True(books < 200, $"Könyvstatisztika: {books} ms");
        Assert.True(register < 200, $"Jelentkezés: {register} ms");
    }

    private static long Measure(Action action)
    {
        var sw = Stopwatch.StartNew();
        action();
        return sw.ElapsedMilliseconds;
    }

    private static string BuildJson()
    {
        var sb = new StringBuilder();
        sb.Append("""{"categories":[{"categoryId":"CAT01","name":"Teszt","active":true}],"books":[""");
        for (int b = 0; b < 100; b++)
            sb.Append($$"""{{(b > 0 ? "," : "")}}{"bookId":"B{{b:D3}}","title":"Könyv {{b}}","author":"Szerző","isbn":"x","publishedYear":2000,"categoryId":"CAT01","active":true}""");

        sb.Append("""],"members":[""");
        int memberCount = Clubs * MembersPerClub;
        for (int m = 1; m <= memberCount; m++)
        {
            string role = m % MembersPerClub == 1 ? "club_leader" : "member";
            sb.Append($$"""{{(m > 1 ? "," : "")}}{"memberId":"M{{m:D5}}","name":"Tag {{m}}","email":"t{{m}}@example.com","role":"{{role}}"}""");
        }

        sb.Append("""],"clubs":[""");
        for (int c = 0; c < Clubs; c++)
        {
            var ids = Enumerable.Range(c * MembersPerClub + 1, MembersPerClub).Select(m => $"\"M{m:D5}\"");
            sb.Append($$"""{{(c > 0 ? "," : "")}}{"clubId":"C{{c:D3}}","name":"Klub {{c}}","description":"x","categoryId":"CAT01","leaderId":"M{{c * MembersPerClub + 1:D5}}","memberIds":[{{string.Join(",", ids)}}],"active":true}""");
        }

        sb.Append("""],"events":[""");
        for (int e = 0; e < Events; e++)
        {
            var at = Now.AddHours(e + 48);
            sb.Append($$"""{{(e > 0 ? "," : "")}}{"eventId":"E{{e:D5}}","clubId":"C{{e % Clubs:D3}}","bookId":"B{{e % 100:D3}}","title":"Esemény {{e}}","dateTime":"{{at:s}}","location":"x","maxCapacity":8,"deadline":"{{at.AddHours(-24):s}}","active":true}""");
        }

        sb.Append("""],"registrations":[""");
        int r = 0;
        for (int e = 0; e < Events; e++)
        {
            int club = e % Clubs;
            for (int i = 0; i < RegsPerEvent; i++, r++)
            {
                int member = club * MembersPerClub + 2 + i;
                string status = i < 8 ? "confirmed" : "waitlisted";
                sb.Append($$"""{{(r > 0 ? "," : "")}}{"registrationId":"R{{r:D6}}","eventId":"E{{e:D5}}","memberId":"M{{member:D5}}","registeredAt":"{{Now.AddMinutes(r):s}}","status":"{{status}}"}""");
            }
        }

        sb.Append("""],"reviews":[""");
        for (int v = 0; v < Reviews; v++)
        {
            int member = v / 100 + 1, book = v % 100;
            sb.Append($$"""{{(v > 0 ? "," : "")}}{"reviewId":"V{{v:D5}}","bookId":"B{{book:D3}}","memberId":"M{{member:D5}}","rating":{{v % 10 + 1}},"comment":"","timestamp":"{{Now.AddMinutes(v):s}}"}""");
        }
        sb.Append("]}");
        return sb.ToString();
    }
}
