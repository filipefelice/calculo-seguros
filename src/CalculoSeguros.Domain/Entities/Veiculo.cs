namespace CalculoSeguros.Domain.Entities;

public class Veiculo
{
    public Guid Id { get; set; }
    public decimal Valor { get; set; }
    public string MarcaModelo { get; set; } = string.Empty;

    public ICollection<Seguro> Seguros { get; set; } = new List<Seguro>();
}
