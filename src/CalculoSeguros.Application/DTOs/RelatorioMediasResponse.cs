namespace CalculoSeguros.Application.DTOs;

public record RelatorioMediasResponse(
    int TotalSeguros,
    decimal MediaValorVeiculo,
    decimal MediaTaxaRisco,
    decimal MediaPremioRisco,
    decimal MediaPremioPuro,
    decimal MediaPremioComercial,
    decimal MediaValorSeguro);
