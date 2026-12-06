using Konyvklub.Core.Domain;
using Konyvklub.Core.Services;
using static Konyvklub.Tests.TestData;

namespace Konyvklub.Tests;

public class EventTests
{
    private readonly Konyvklub.Core.Data.LibraryData _data = Create();
    private readonly EventService _service;

    public EventTests() => _service = new EventService(_data, new TestClock(Now));

    private void CreateFails(NewEvent input, string message, string leaderId = "L1") =>
        Fails(() => _service.Create(M(_data, leaderId), input), message);

    [Fact]
    public void ErvenyesEsemenyLetrejon()
    {
        var ev = _service.Create(M(_data, "L1"), Event(Now.AddDays(20), Now.AddDays(18)));
        Assert.Equal("E2", ev.Id);
        Assert.True(ev.Active);
        Assert.Equal(2, _data.Events.Count);
    }

    [Fact]
    public void MultbeliIdopont() => CreateFails(Event(Now.AddHours(-1), Now.AddHours(-2)), "múltban");

    [Fact]
    public void HataridoAzEsemenyUtan() => CreateFails(Event(Now.AddDays(20), Now.AddDays(21)), "esemény előtt");

    [Fact]
    public void LejartHataridovel() => CreateFails(Event(Now.AddDays(20), Now.AddHours(-1)), "már lejárt");

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void RosszLetszam(int capacity) => CreateFails(Event(Now.AddDays(20), Now.AddDays(18), capacity), "legalább 1");

    [Fact]
    public void MasKlubjabaNemHozhatLetre() => CreateFails(Event(Now.AddDays(20), Now.AddDays(18)), "saját klubodban", "L2");

    [Fact]
    public void InaktivKonyvhozNemHozhatoLetre() =>
        CreateFails(Event(Now.AddDays(20), Now.AddDays(18), bookId: "B2"), "Inaktív könyvhöz");

    [Fact]
    public void InaktivKlubbanNemHozhatoLetre()
    {
        _data.FindClub("C1")!.Deactivate();
        CreateFails(Event(Now.AddDays(20), Now.AddDays(18)), "Inaktív klubban");
    }

    [Fact]
    public void UresMegnevezes() =>
        CreateFails(Event(Now.AddDays(20), Now.AddDays(18)) with { Title = "   " }, "nem lehet üres");

    [Fact]
    public void KeresesCsakANyitottEsemenyeketAdjaVissza()
    {
        _data.Clubs.Add(new Club { Id = "C2", Name = "Másik kör", Description = "x", CategoryId = "CAT01", LeaderId = "L2", MemberIds = { "L2", "X1" } });
        var cancelled = NewEvent("E2", Now.AddDays(10), Now.AddDays(5));
        cancelled.Cancel();
        _data.Events.Add(cancelled);
        _data.Events.Add(NewEvent("E3", Now.AddDays(10), Now.AddHours(-1)));
        _data.Events.Add(NewEvent("E4", Now.AddHours(-1), Now.AddDays(-1)));
        _data.Events.Add(NewEvent("E5", Now.AddDays(10), Now.AddDays(5), clubId: "C2"));

        var found = _service.Search(M(_data, "M1"), new EventFilter());

        Assert.Equal(new[] { "E1" }, found.Select(e => e.Id));
    }

    [Fact]
    public void KeresesDatumszuroBeleszamitjaAHatarnapokat()
    {
        _data.Events.Add(NewEvent("E2", Now.AddDays(3), Now.AddDays(2)));
        _data.Events.Add(NewEvent("E3", Now.AddDays(20), Now.AddDays(18)));
        var day = DateOnly.FromDateTime(Now.AddDays(10));

        var found = _service.Search(M(_data, "M1"), new EventFilter(From: day, To: day));
        var all = _service.Search(M(_data, "M1"), new EventFilter());

        Assert.Equal(new[] { "E1" }, found.Select(e => e.Id));
        Assert.Equal(new[] { "E2", "E1", "E3" }, all.Select(e => e.Id));
    }
}
