using CalculoSeguros.Application.DTOs;

namespace CalculoSeguros.Application.Services;

public interface ISeguroAppService
{
    Task<SeguroResponse> CreateAsync(CreateSeguroRequest request, CancellationToken cancellationToken = default);
    Task<SeguroResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SeguroResponse>> SearchAsync(string? cpf, string? marcaModelo, CancellationToken cancellationToken = default);
    Task<RelatorioMediasResponse> GetRelatorioMediasAsync(CancellationToken cancellationToken = default);
}
