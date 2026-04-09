namespace SistemaChamado.DTOs;

public class ResultadoOperacao
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;

    public static ResultadoOperacao Ok(string mensagem) =>
        new() { Sucesso = true, Mensagem = mensagem };

    public static ResultadoOperacao Falha(string mensagem) =>
        new() { Sucesso = false, Mensagem = mensagem };
}
