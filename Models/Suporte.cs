namespace SistemaChamado.Models;

public class Suporte
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string HashSenha { get; set; } = string.Empty;
    public string SaltSenha { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; } = DateTime.Now;
}
