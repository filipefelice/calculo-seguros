using CalculoSeguros.Application.DTOs;
using CalculoSeguros.Application.Interfaces;
using CalculoSeguros.Domain.Entities;

namespace CalculoSeguros.Application.Services;

public class SeguroAppService : ISeguroAppService
{
    private readonly ISeguroRepository _seguroRepository;
    private readonly IVeiculoRepository _veiculoRepository;
    private readonly ISeguradoRepository _seguradoRepository;
    private readonly ISeguroCalculationService _calculationService;

    public SeguroAppService(
        ISeguroRepository seguroRepository,
        IVeiculoRepository veiculoRepository,
        ISeguradoRepository seguradoRepository,
        ISeguroCalculationService calculationService)
    {
        _seguroRepository = seguroRepository;
        _veiculoRepository = veiculoRepository;
        _seguradoRepository = seguradoRepository;
        _calculationService = calculationService;
    }

    public async Task<SeguroResponse> CreateAsync(CreateSeguroRequest request, CancellationToken cancellationToken = default)
    {
        var result = _calculationService.Calculate(request.ValorVeiculo);

        var segurado = await _seguradoRepository.GetByCpfAsync(request.CpfSegurado, cancellationToken)
            ?? await _seguradoRepository.AddAsync(new Segurado
            {
                Id = Guid.NewGuid(),
                Nome = request.NomeSegurado,
                Cpf = request.CpfSegurado,
                Idade = request.IdadeSegurado
            }, cancellationToken);

        var veiculo = await _veiculoRepository.AddAsync(new Veiculo
        {
            Id = Guid.NewGuid(),
            Valor = request.ValorVeiculo,
            MarcaModelo = request.MarcaModeloVeiculo
        }, cancellationToken);

        var seguroEntity = await _seguroRepository.AddAsync(new Seguro
        {
            Id = Guid.NewGuid(),
            VeiculoId = veiculo.Id,
            SeguradoId = segurado.Id,
            TaxaRisco = result.TaxaRisco,
            PremioRisco = result.PremioRisco,
            PremioPuro = result.PremioPuro,
            PremioComercial = result.PremioComercial,
            DataCalculo = DateTime.UtcNow
        }, cancellationToken);

        return MapToResponse(seguroEntity, veiculo, segurado);
    }

    public async Task<SeguroResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var seguro = await _seguroRepository.GetByIdAsync(id, cancellationToken);
        return seguro == null ? null : MapToResponse(seguro, seguro.Veiculo, seguro.Segurado);
    }

    public async Task<IReadOnlyList<SeguroResponse>> SearchAsync(string? cpf, string? marcaModelo, CancellationToken cancellationToken = default)
    {
        var seguros = await _seguroRepository.SearchAsync(cpf, marcaModelo, cancellationToken);
        return seguros.Select(s => MapToResponse(s, s.Veiculo, s.Segurado)).ToList();
    }

    public async Task<RelatorioMediasResponse> GetRelatorioMediasAsync(CancellationToken cancellationToken = default)
    {
        var seguros = await _seguroRepository.GetAllAsync(cancellationToken);
        if (seguros.Count == 0)
            return new RelatorioMediasResponse(0, 0, 0, 0, 0, 0, 0);

        var count = seguros.Count;
        return new RelatorioMediasResponse(
            count,
            seguros.Average(s => s.Veiculo.Valor),
            seguros.Average(s => s.TaxaRisco),
            seguros.Average(s => s.PremioRisco),
            seguros.Average(s => s.PremioPuro),
            seguros.Average(s => s.PremioComercial),
            seguros.Average(s => s.PremioComercial));
    }

    private static SeguroResponse MapToResponse(Seguro seguro, Veiculo veiculo, Segurado segurado) =>
        new(
            seguro.Id,
            seguro.VeiculoId,
            seguro.SeguradoId,
            veiculo.Valor,
            veiculo.MarcaModelo,
            segurado.Nome,
            segurado.Cpf,
            segurado.Idade,
            seguro.TaxaRisco,
            seguro.PremioRisco,
            seguro.PremioPuro,
            seguro.PremioComercial,
            seguro.PremioComercial,
            seguro.DataCalculo);
}
