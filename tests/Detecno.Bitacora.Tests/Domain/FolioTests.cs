using Detecno.Bitacora.Domain.ValueObjects;

namespace Detecno.Bitacora.Tests.Domain;

public class FolioTests
{
    [Theory]
    [InlineData(2026, 1, "BS-2026-0001")]
    [InlineData(2026, 42, "BS-2026-0042")]
    [InlineData(2025, 9999, "BS-2025-9999")]
    public void Format_GeneraElFolioConElFormatoEsperado(int year, int sequence, string expected)
    {
        Assert.Equal(expected, Folio.Format(year, sequence));
    }

    [Theory]
    [InlineData("BS-2026-0001")]
    [InlineData("BS-2025-9999")]
    public void IsValid_ConFormatoCorrecto_DevuelveTrue(string folio)
    {
        Assert.True(Folio.IsValid(folio));
    }

    [Theory]
    [InlineData("BS-2026-1")]
    [InlineData("BS-26-0001")]
    [InlineData("2026-0001")]
    [InlineData("BS-2026-0001-X")]
    [InlineData("")]
    public void IsValid_ConFormatoIncorrecto_DevuelveFalse(string folio)
    {
        Assert.False(Folio.IsValid(folio));
    }

    [Fact]
    public void ParseSequence_ConFolioValido_DevuelveLaSecuencia()
    {
        Assert.Equal(42, Folio.ParseSequence("BS-2026-0042"));
    }

    [Fact]
    public void ParseSequence_ConFolioInvalido_LanzaFormatException()
    {
        Assert.Throws<FormatException>(() => Folio.ParseSequence("folio-invalido"));
    }
}
