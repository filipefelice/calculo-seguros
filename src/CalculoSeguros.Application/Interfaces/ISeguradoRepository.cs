using CalculoSeguros.Domain.Entities;

namespace CalculoSeguros.Application.Interfaces;

public interface ISeguradoRepository
{
    Task<Segurado?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Segurado?> GetByCpfAsync(string cpf, CancellationToken cancellationToken = default);
    Task<Segurado> AddAsync(Segurado segurado, CancellationToken cancellationToken = default);
}
