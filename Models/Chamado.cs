namespace SistemaChamado.Models;

public class Chamado
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public string EmailCliente { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public StatusChamado Status { get; set; } = StatusChamado.Aberto;
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public DateTime? DataResolucao { get; set; }
    public Guid? SuporteId { get; set; }
    public string ResolvidoPor { get; set; } = string.Empty;
}
