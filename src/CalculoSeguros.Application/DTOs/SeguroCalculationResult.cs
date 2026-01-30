namespace CalculoSeguros.Application.DTOs;

public record SeguroCalculationResult(
    decimal TaxaRisco,
    decimal PremioRisco,
    decimal PremioPuro,
    decimal PremioComercial,
    decimal ValorSeguro);
