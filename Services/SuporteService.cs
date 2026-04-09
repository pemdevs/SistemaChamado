using SistemaChamado.DTOs;
using SistemaChamado.Models;
using SistemaChamado.Repositories;
using SistemaChamado.Utils;

namespace SistemaChamado.Services;

public class SuporteService
{
    private readonly SuporteRepository _suporteRepository;
    private readonly SenhaService _senhaService;

    public SuporteService(SuporteRepository suporteRepository, SenhaService senhaService)
    {
        _suporteRepository = suporteRepository;
        _senhaService = senhaService;
    }

    public ResultadoOperacao Cadastrar(CadastroSuporteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Senha))
        {
            return ResultadoOperacao.Falha("Preencha todos os campos.");
        }

        if (!Validador.EmailTemFormatoValido(request.Email))
        {
            return ResultadoOperacao.Falha("Email invalido.");
        }

        if (request.Senha.Length < 6)
        {
            return ResultadoOperacao.Falha("A senha deve ter no minimo 6 caracteres.");
        }

        if (_suporteRepository.BuscarPorEmail(request.Email) is not null)
        {
            return ResultadoOperacao.Falha("Ja existe suporte com esse email.");
        }

        var (hash, salt) = _senhaService.GerarHash(request.Senha);

        var suporte = new Suporte
        {
            Nome = request.Nome.Trim(),
            Email = request.Email.Trim(),
            HashSenha = hash,
            SaltSenha = salt
        };

        _suporteRepository.Adicionar(suporte);

        return ResultadoOperacao.Ok("Suporte cadastrado com sucesso.");
    }

    public Suporte? Login(LoginRequest request)
    {
        var suporte = _suporteRepository.BuscarPorEmail(request.Email.Trim());

        if (suporte is null)
        {
            return null;
        }

        var senhaValida = _senhaService.VerificarSenha(
            request.Senha,
            suporte.HashSenha,
            suporte.SaltSenha);

        return senhaValida ? suporte : null;
    }
}
