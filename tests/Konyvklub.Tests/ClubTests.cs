using Konyvklub.Core.Services;
using static Konyvklub.Tests.TestData;

namespace Konyvklub.Tests;

public class ClubTests
{
    private readonly Konyvklub.Core.Data.LibraryData _data = Create();
    private readonly ClubService _service;

    public ClubTests() => _service = new ClubService(_data);

    [Fact]
    public void CsatlakozasAktivKlubhoz()
    {
        _service.Join(M(_data, "X1"), "C1");
        Assert.True(_data.FindClub("C1")!.IsMember("X1"));
    }

    [Fact]
    public void KetszerNemCsatlakozhat() => Fails(() => _service.Join(M(_data, "M1"), "C1"), "Már tagja");

    [Fact]
    public void InaktivKlubhozNemCsatlakozhat()
    {
        _service.Deactivate(M(_data, "L1"), "C1");
        Fails(() => _service.Join(M(_data, "X1"), "C1"), "Inaktív klubhoz");
    }

    [Fact]
    public void UjKlubVezetojeAzElsoTag()
    {
        var club = _service.Create(M(_data, "L2"), "Krimi kör", "Krimik", "CAT01");
        Assert.Equal("L2", club.LeaderId);
        Assert.Equal(new[] { "L2" }, club.MemberIds);
        Assert.True(club.Active);
    }

    [Fact]
    public void FoglaltKlubnevKisNagybetutolFuggetlenul() =>
        Fails(() => _service.Create(M(_data, "L2"), "SCI-FI KÖR", "x", "CAT01"), "Már van ilyen nevű");

    [Fact]
    public void TagNemHozhatLetreKlubot() =>
        Fails(() => _service.Create(M(_data, "M1"), "Új kör", "x", "CAT01"), "csak klubvezető");

    [Fact]
    public void MasKlubjatNemInaktivalhatja() =>
        Fails(() => _service.Deactivate(M(_data, "L2"), "C1"), "saját klubodat");
}
