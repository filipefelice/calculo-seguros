namespace CalculoSeguros.Domain.Entities;

public class Seguro
{
    public Guid Id { get; set; }
    public Guid VeiculoId { get; set; }
    public Guid SeguradoId { get; set; }
    public decimal TaxaRisco { get; set; }
    public decimal PremioRisco { get; set; }
    public decimal PremioPuro { get; set; }
    public decimal PremioComercial { get; set; }
    public DateTime DataCalculo { get; set; }

    public Veiculo Veiculo { get; set; } = null!;
    public Segurado Segurado { get; set; } = null!;
}
