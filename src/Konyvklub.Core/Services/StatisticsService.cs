using Konyvklub.Core.Data;
using Konyvklub.Core.Domain;

namespace Konyvklub.Core.Services;

public class StatisticsService(LibraryData data)
{
    public List<ClubStat> MostActiveClubs(DateOnly from, DateOnly to)
    {
        CheckPeriod(from, to);
        return data.Events
            .Where(e => e.Active && InPeriod(e.DateTime, from, to))
            .GroupBy(e => e.ClubId)
            .Select(g => new ClubStat(
                data.FindClub(g.Key)?.Name ?? g.Key,
                g.Sum(e => data.RegistrationsOf(e.Id).Count(r => r.Status == RegistrationStatus.Confirmed))))
            .OrderByDescending(s => s.ConfirmedCount)
            .ThenBy(s => s.ClubName)
            .ToList();
    }

    public List<BookStat> TopBooks(DateOnly from, DateOnly to)
    {
        CheckPeriod(from, to);
        return data.Reviews
            .Where(r => InPeriod(r.Timestamp, from, to))
            .GroupBy(r => r.BookId)
            .Select(g => new BookStat(data.FindBook(g.Key)?.Title ?? g.Key, g.Average(r => r.Rating), g.Count()))
            .OrderByDescending(s => s.Average)
            .ThenByDescending(s => s.Count)
            .ThenBy(s => s.Title)
            .Take(5)
            .ToList();
    }

    private static bool InPeriod(DateTime t, DateOnly from, DateOnly to)
    {
        var d = DateOnly.FromDateTime(t);
        return d >= from && d <= to;
    }

    private static void CheckPeriod(DateOnly from, DateOnly to)
    {
        if (from > to)
            throw new BusinessRuleException("A kezdő dátum nem lehet későbbi a záró dátumnál.");
    }
}
