namespace CalculoSeguros.Application.DTOs;

public record SeguroResponse(
    Guid Id,
    Guid VeiculoId,
    Guid SeguradoId,
    decimal ValorVeiculo,
    string MarcaModeloVeiculo,
    string NomeSegurado,
    string CpfSegurado,
    int IdadeSegurado,
    decimal TaxaRisco,
    decimal PremioRisco,
    decimal PremioPuro,
    decimal PremioComercial,
    decimal ValorSeguro,
    DateTime DataCalculo);
