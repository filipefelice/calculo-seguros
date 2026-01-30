namespace CalculoSeguros.Application.DTOs;

public record CreateSeguroRequest(
    decimal ValorVeiculo,
    string MarcaModeloVeiculo,
    string NomeSegurado,
    string CpfSegurado,
    int IdadeSegurado);
