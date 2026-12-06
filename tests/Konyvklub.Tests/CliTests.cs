using Konyvklub.Cli;
using static Konyvklub.Tests.TestData;

namespace Konyvklub.Tests;

public class CliTests
{
    private static readonly string DataFile = Path.Combine(AppContext.BaseDirectory, "data.json");

    private static (int Code, string Output) Run(string input, string? file = null)
    {
        var output = new StringWriter();
        int code = Program.Run(new[] { file ?? DataFile }, new StringReader(input), output, new TestClock(Now));
        return (code, output.ToString());
    }

    [Fact]
    public void TeliEsemenyreJelentkezesVarolistara()
    {
        var (code, output) = Run("1\n2\n3\nn\n\n\n1\n0\n0\n");

        Assert.Equal(0, code);
        Assert.Contains("várólistára kerültél (2. hely)", output);
    }

    [Fact]
    public void LemondaskorAVarolistasMegkapjaAHelyet()
    {
        var (code, output) = Run("1\n4\n5\n4\n0\n0\n");

        Assert.Equal(0, code);
        Assert.Contains("A felszabadult helyet Tóth Bence kapta meg", output);
    }

    [Fact]
    public void HibasFajlnal1EsKilepesiKod()
    {
        var (code, output) = Run("", "nincs-ilyen.json");

        Assert.Equal(1, code);
        Assert.Contains("Nem sikerült betölteni", output);
    }
}
