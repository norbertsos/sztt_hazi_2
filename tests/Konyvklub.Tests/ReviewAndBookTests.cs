using Konyvklub.Core.Services;
using static Konyvklub.Tests.TestData;

namespace Konyvklub.Tests;

public class ReviewAndBookTests
{
    private readonly Konyvklub.Core.Data.LibraryData _data = Create();
    private readonly TestClock _clock = new(Now);

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void ErtekelesTartomanyonKivul(int rating)
    {
        var service = new ReviewService(_data, _clock);
        Fails(() => service.Rate(M(_data, "M1"), "B1", rating, null), "1 és 10 között");
    }

    [Fact]
    public void MasodikErtekelesFelulirja()
    {
        var service = new ReviewService(_data, _clock);
        service.Rate(M(_data, "M1"), "B1", 4, "közepes");
        _clock.Current = Now.AddDays(1);
        var review = service.Rate(M(_data, "M1"), "B1", 9, "újraolvasva jobb");

        Assert.Single(_data.Reviews);
        Assert.Equal(9, review.Rating);
        Assert.Equal(Now.AddDays(1), review.Timestamp);
    }

    [Theory]
    [InlineData("123", "10 vagy 13")]
    [InlineData("978963059999A", "10 vagy 13")]
    [InlineData("9789630599999", "Már van könyv")]
    public void HibasVagyFoglaltIsbn(string isbn, string message)
    {
        var service = new BookService(_data, _clock);
        Fails(() => service.Add(new BookInput("Új könyv", "Szerző", isbn, 2000, "CAT01")), message);
    }

    [Fact]
    public void JovobeliKiadasiEv()
    {
        var service = new BookService(_data, _clock);
        Fails(() => service.Add(new BookInput("Új könyv", "Szerző", "9780306406157", 2030, "CAT01")), "jövőbeli");
    }
}
