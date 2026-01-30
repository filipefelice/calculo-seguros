using CalculoSeguros.Domain.Entities;

namespace CalculoSeguros.Application.Interfaces;

public interface IVeiculoRepository
{
    Task<Veiculo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Veiculo> AddAsync(Veiculo veiculo, CancellationToken cancellationToken = default);
}
