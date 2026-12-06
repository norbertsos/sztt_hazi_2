using Konyvklub.Core.Domain;
using Konyvklub.Core.Services;
using static Konyvklub.Tests.TestData;

namespace Konyvklub.Tests;

public class RegistrationTests
{
    private readonly Konyvklub.Core.Data.LibraryData _data = Create();
    private readonly TestClock _clock = new(Now);
    private readonly RegistrationService _service;

    public RegistrationTests() => _service = new RegistrationService(_data, _clock);

    private Registration Register(string memberId) => _service.Register(M(_data, memberId), "E1");

    [Fact]
    public void SzabadHelynelElfogadott()
    {
        Assert.Equal(RegistrationStatus.Confirmed, Register("M1").Status);
    }

    [Fact]
    public void TeliEsemenynelVarolistara()
    {
        Register("M1");
        var reg = Register("M2");
        Assert.Equal(RegistrationStatus.Waitlisted, reg.Status);
        Assert.Equal(1, _service.WaitlistPosition(reg));
    }

    [Fact]
    public void LemondaskorElsoVarolistasElolep()
    {
        var first = Register("M1");
        _clock.Current = Now.AddMinutes(1);
        var second = Register("M2");
        _clock.Current = Now.AddMinutes(2);
        var third = Register("M3");

        var promoted = _service.Cancel(M(_data, "M1"), first.Id);

        Assert.Same(second, promoted);
        Assert.Equal(RegistrationStatus.Confirmed, second.Status);
        Assert.Equal(RegistrationStatus.Waitlisted, third.Status);
    }

    [Fact]
    public void LemondottEsemenynelNincsEloleptetes()
    {
        var first = Register("M1");
        var second = Register("M2");
        _data.FindEvent("E1")!.Cancel();

        var promoted = _service.Cancel(M(_data, "M1"), first.Id);

        Assert.Null(promoted);
        Assert.Equal(RegistrationStatus.Waitlisted, second.Status);
    }

    [Fact]
    public void LemondottEsemenyreNemJelentkezhet()
    {
        _data.FindEvent("E1")!.Cancel();
        Fails(() => Register("M1"), "le van mondva");
    }

    [Fact]
    public void DuplaJelentkezesTilos()
    {
        Register("M1");
        Fails(() => Register("M1"), "már jelentkeztél");
    }

    [Fact]
    public void LemondasUtanSemJelentkezhetUjra()
    {
        var reg = Register("M1");
        _service.Cancel(M(_data, "M1"), reg.Id);
        Fails(() => Register("M1"), "már jelentkeztél");
    }

    [Fact]
    public void NemKlubtagNemJelentkezhet() => Fails(() => Register("X1"), "saját klubod");

    [Fact]
    public void HataridoUtanNemJelentkezhet()
    {
        _clock.Current = Now.AddDays(6);
        Fails(() => Register("M1"), "határidő lejárt");
    }

    [Fact]
    public void HataridoUtanNemMondhatoLe()
    {
        var reg = Register("M1");
        _clock.Current = Now.AddDays(5).AddMinutes(1);
        Fails(() => _service.Cancel(M(_data, "M1"), reg.Id), "már nem mondhatod le");
    }

    [Fact]
    public void HataridoPillanatabanMegLemondhato()
    {
        var reg = Register("M1");
        _clock.Current = Now.AddDays(5);
        _service.Cancel(M(_data, "M1"), reg.Id);
        Assert.Equal(RegistrationStatus.Cancelled, reg.Status);
    }

    [Fact]
    public void MasJelentkezeseNemMondhatoLe()
    {
        var reg = Register("M1");
        Fails(() => _service.Cancel(M(_data, "M2"), reg.Id), "saját jelentkezésedet");
    }
}
