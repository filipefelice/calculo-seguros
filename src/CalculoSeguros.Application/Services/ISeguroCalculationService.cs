using CalculoSeguros.Application.DTOs;

namespace CalculoSeguros.Application.Services;

public interface ISeguroCalculationService
{
    SeguroCalculationResult Calculate(decimal valorVeiculo);
}
