using CalculoSeguros.Application.Interfaces;
using CalculoSeguros.Domain.Entities;
using CalculoSeguros.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CalculoSeguros.Infrastructure.Repositories;

public class SeguroRepository : ISeguroRepository
{
    private readonly SegurosDbContext _context;

    public SeguroRepository(SegurosDbContext context) => _context = context;

    public async Task<Seguro?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Seguros
            .Include(s => s.Veiculo)
            .Include(s => s.Segurado)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Seguro>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Seguros
            .Include(s => s.Veiculo)
            .Include(s => s.Segurado)
            .OrderByDescending(s => s.DataCalculo)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Seguro>> SearchAsync(string? cpf, string? marcaModelo, CancellationToken cancellationToken = default)
    {
        var query = _context.Seguros
            .Include(s => s.Veiculo)
            .Include(s => s.Segurado)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(cpf))
            query = query.Where(s => s.Segurado.Cpf.Contains(cpf));
        if (!string.IsNullOrWhiteSpace(marcaModelo))
            query = query.Where(s => s.Veiculo.MarcaModelo.Contains(marcaModelo));

        return await query.OrderByDescending(s => s.DataCalculo).ToListAsync(cancellationToken);
    }

    public async Task<Seguro> AddAsync(Seguro seguro, CancellationToken cancellationToken = default)
    {
        _context.Seguros.Add(seguro);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(seguro)
            .Reference(s => s.Veiculo)
            .LoadAsync(cancellationToken);
        await _context.Entry(seguro)
            .Reference(s => s.Segurado)
            .LoadAsync(cancellationToken);
        return seguro;
    }
}
