using Konyvklub.Core.Data;

namespace Konyvklub.Tests;

public class LoaderTests
{
    private const string Valid = """
    {
      "categories": [ { "categoryId": "CAT01", "name": "Sci-Fi", "active": true } ],
      "books": [ { "bookId": "B1", "title": "Dűne", "author": "Frank Herbert", "isbn": "9789630599999", "publishedYear": 1965, "categoryId": "CAT01", "active": true } ],
      "members": [
        { "memberId": "M1", "name": "Anna", "email": "anna@example.com", "role": "club_leader" },
        { "memberId": "M2", "name": "Péter", "email": "peter@example.com", "role": "member" }
      ],
      "clubs": [ { "clubId": "C1", "name": "Kör", "description": "x", "categoryId": "CAT01", "leaderId": "M1", "memberIds": ["M1", "M2"], "active": true } ],
      "events": [ { "eventId": "E1", "clubId": "C1", "bookId": "B1", "title": "Est", "dateTime": "2027-03-01T18:00:00", "location": "Könyvtár", "maxCapacity": 1, "deadline": "2027-02-28T12:00:00", "active": true } ],
      "registrations": [ { "registrationId": "REG01", "eventId": "E1", "memberId": "M2", "registeredAt": "2027-01-01T10:00:00", "status": "confirmed" } ],
      "reviews": [ { "reviewId": "REV01", "bookId": "B1", "memberId": "M2", "rating": 8, "comment": "jó", "timestamp": "2027-01-02T10:00:00" } ]
    }
    """;

    private readonly JsonDataLoader _loader = new();

    private void Fails(string json, string message)
    {
        var ex = Assert.Throws<DataLoadException>(() => _loader.LoadFromString(json));
        Assert.Contains(ex.Errors, e => e.Contains(message));
    }

    [Fact]
    public void ErvenyesFajlBetoltodik()
    {
        var data = _loader.LoadFromString(Valid);
        Assert.Single(data.Events);
        Assert.Equal("M2", data.FindRegistration("REG01")!.MemberId);
    }

    [Fact]
    public void HibasJsonSzintaxis() => Fails("{ \"books\": [ ", "Hibás JSON");

    [Fact]
    public void NemLetezoKonyvreHivatkozoEsemeny() =>
        Fails(Valid.Replace("\"bookId\": \"B1\", \"title\": \"Est\"", "\"bookId\": \"B999\", \"title\": \"Est\""), "nem létező könyv: B999");

    [Fact]
    public void IsmeretlenSzerepkor() => Fails(Valid.Replace("\"role\": \"member\"", "\"role\": \"admin\""), "ismeretlen role");

    [Fact]
    public void ErtekelesTartomanyonKivul() => Fails(Valid.Replace("\"rating\": 8", "\"rating\": 11"), "1 és 10 között");

    [Fact]
    public void HataridoAzEsemenyUtan() => Fails(Valid.Replace("2027-02-28T12:00:00", "2027-03-02T12:00:00"), "deadline");

    [Fact]
    public void TobbElfogadottJelentkezesMintALetszam()
    {
        string json = Valid.Replace("\"status\": \"confirmed\" }", """
            "status": "confirmed" },
            { "registrationId": "REG02", "eventId": "E1", "memberId": "M1", "registeredAt": "2027-01-01T11:00:00", "status": "confirmed" }
            """);
        Fails(json, "több elfogadott jelentkezés");
    }

    [Fact]
    public void NemLetezoFajl()
    {
        var ex = Assert.Throws<DataLoadException>(() => _loader.Load("nincs-ilyen-fajl.json"));
        Assert.Contains("nem található", ex.Errors[0]);
    }
}
