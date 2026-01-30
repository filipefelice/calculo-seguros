using CalculoSeguros.Application.Interfaces;
using CalculoSeguros.Domain.Entities;
using CalculoSeguros.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CalculoSeguros.Infrastructure.Repositories;

public class SeguradoRepository : ISeguradoRepository
{
    private readonly SegurosDbContext _context;

    public SeguradoRepository(SegurosDbContext context) => _context = context;

    public async Task<Segurado?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Segurados.FindAsync([id], cancellationToken);

    public async Task<Segurado?> GetByCpfAsync(string cpf, CancellationToken cancellationToken = default) =>
        await _context.Segurados.FirstOrDefaultAsync(s => s.Cpf == cpf, cancellationToken);

    public async Task<Segurado> AddAsync(Segurado segurado, CancellationToken cancellationToken = default)
    {
        _context.Segurados.Add(segurado);
        await _context.SaveChangesAsync(cancellationToken);
        return segurado;
    }
}
