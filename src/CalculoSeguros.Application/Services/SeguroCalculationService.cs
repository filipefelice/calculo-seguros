using CalculoSeguros.Application.DTOs;
using CalculoSeguros.Domain.Constants;

namespace CalculoSeguros.Application.Services;

public class SeguroCalculationService : ISeguroCalculationService
{
    public SeguroCalculationResult Calculate(decimal valorVeiculo)
    {
        if (valorVeiculo <= 0)
            throw new ArgumentException("Valor do veículo deve ser maior que zero.", nameof(valorVeiculo));

        var taxaRiscoPercentual = (valorVeiculo * 5) / (2 * valorVeiculo) / 100m;
        var premioRisco = taxaRiscoPercentual * valorVeiculo;
        var premioPuro = premioRisco * (1 + InsuranceConstants.MargemSeguranca);
        var premioComercial = premioPuro * (1 + InsuranceConstants.Lucro);

        return new SeguroCalculationResult(
            taxaRiscoPercentual,
            premioRisco,
            premioPuro,
            premioComercial,
            Math.Round(premioComercial, 2));
    }
}
