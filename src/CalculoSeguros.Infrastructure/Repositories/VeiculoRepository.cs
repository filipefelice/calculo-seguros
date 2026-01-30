using CalculoSeguros.Application.Interfaces;
using CalculoSeguros.Domain.Entities;
using CalculoSeguros.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CalculoSeguros.Infrastructure.Repositories;

public class VeiculoRepository : IVeiculoRepository
{
    private readonly SegurosDbContext _context;

    public VeiculoRepository(SegurosDbContext context) => _context = context;

    public async Task<Veiculo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Veiculos.FindAsync([id], cancellationToken);

    public async Task<Veiculo> AddAsync(Veiculo veiculo, CancellationToken cancellationToken = default)
    {
        _context.Veiculos.Add(veiculo);
        await _context.SaveChangesAsync(cancellationToken);
        return veiculo;
    }
}
