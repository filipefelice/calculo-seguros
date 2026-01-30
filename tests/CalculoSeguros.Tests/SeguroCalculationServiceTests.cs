using CalculoSeguros.Application.Services;
using Xunit;

namespace CalculoSeguros.Tests;

public class SeguroCalculationServiceTests
{
    private readonly SeguroCalculationService _service = new();

    [Fact]
    public void Calcular_ComValor10000_RetornaValorSeguroConformeDocumentacao()
    {
        var result = _service.Calculate(10_000m);

        Assert.Equal(0.025m, result.TaxaRisco);
        Assert.Equal(250m, result.PremioRisco);
        Assert.Equal(257.50m, result.PremioPuro);
        Assert.Equal(270.38m, result.ValorSeguro);
    }

    [Fact]
    public void Calcular_ComValorPositivo_RetornaValorSeguroPositivo()
    {
        var result = _service.Calculate(50_000m);

        Assert.True(result.TaxaRisco > 0);
        Assert.True(result.PremioRisco > 0);
        Assert.True(result.PremioPuro > 0);
        Assert.True(result.ValorSeguro > 0);
    }

    [Fact]
    public void Calcular_ComValorZero_LancaArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() => _service.Calculate(0));
        Assert.Contains("maior que zero", ex.Message);
    }

    [Fact]
    public void Calcular_ComValorNegativo_LancaArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _service.Calculate(-100m));
    }
}
