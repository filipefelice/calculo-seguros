namespace CalculoSeguros.Domain.Entities;

public class Segurado
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public int Idade { get; set; }

    public ICollection<Seguro> Seguros { get; set; } = new List<Seguro>();
}
