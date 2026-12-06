using Konyvklub.Core.Domain;
using Konyvklub.Core.Services;
using static Konyvklub.Tests.TestData;

namespace Konyvklub.Tests;

public class StatisticsTests
{
    private static readonly DateOnly From = new(2027, 1, 1), To = new(2027, 12, 31);
    private readonly Konyvklub.Core.Data.LibraryData _data = Create();

    private void AddRegistration(string id, string memberId, RegistrationStatus status) =>
        _data.Registrations.Add(new Registration(status) { Id = id, EventId = "E1", MemberId = memberId });

    private void AddBook(int n, params int[] ratings)
    {
        _data.Books.Add(new Book { Id = "B" + n, Title = "Könyv " + n, Author = "a", Isbn = "x", CategoryId = "CAT01" });
        for (int i = 0; i < ratings.Length; i++)
            _data.Reviews.Add(new Review(ratings[i], "", Now) { Id = $"R{n}_{i}", BookId = "B" + n, MemberId = "M" + (i + 1) });
    }

    [Fact]
    public void KezdoDatumAZaroUtan() =>
        Fails(() => new StatisticsService(_data).TopBooks(To, From), "kezdő dátum");

    [Fact]
    public void LemondottJelentkezesNemSzamit()
    {
        AddRegistration("REG1", "M1", RegistrationStatus.Confirmed);
        AddRegistration("REG2", "M2", RegistrationStatus.Cancelled);

        var stats = new StatisticsService(_data).MostActiveClubs(From, To);

        Assert.Equal(1, Assert.Single(stats).ConfirmedCount);
    }

    [Fact]
    public void LemondottEsemenyNemSzamit()
    {
        AddRegistration("REG1", "M1", RegistrationStatus.Confirmed);
        _data.FindEvent("E1")!.Cancel();

        Assert.Empty(new StatisticsService(_data).MostActiveClubs(From, To));
    }

    [Fact]
    public void IdoszakHatarnapjaiBeleszamitanak()
    {
        AddRegistration("REG1", "M1", RegistrationStatus.Confirmed);
        AddBook(3, 7);
        var eventDay = DateOnly.FromDateTime(Now.AddDays(10));
        var reviewDay = DateOnly.FromDateTime(Now);
        var service = new StatisticsService(_data);

        Assert.Single(service.MostActiveClubs(eventDay, eventDay));
        Assert.Single(service.TopBooks(reviewDay, reviewDay));
        Assert.Empty(service.MostActiveClubs(eventDay.AddDays(1), eventDay.AddDays(5)));
    }

    [Fact]
    public void ToplistaLegfeljebbOtKonyv()
    {
        for (int n = 3; n <= 9; n++)
            AddBook(n, n);

        var top = new StatisticsService(_data).TopBooks(From, To);

        Assert.Equal(new[] { "Könyv 9", "Könyv 8", "Könyv 7", "Könyv 6", "Könyv 5" }, top.Select(b => b.Title));
    }

    [Fact]
    public void EgyenloAtlagnalATobbErtekelesNyer()
    {
        AddBook(3, 8);
        AddBook(4, 7, 9);

        var top = new StatisticsService(_data).TopBooks(From, To);

        Assert.Equal("Könyv 4", top[0].Title);
        Assert.Equal(2, top[0].Count);
    }
}
