using CalculoSeguros.Domain.Entities;

namespace CalculoSeguros.Application.Interfaces;

public interface ISeguroRepository
{
    Task<Seguro?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Seguro>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Seguro>> SearchAsync(string? cpf, string? marcaModelo, CancellationToken cancellationToken = default);
    Task<Seguro> AddAsync(Seguro seguro, CancellationToken cancellationToken = default);
}
