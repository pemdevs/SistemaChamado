using SistemaChamado.DTOs;
using SistemaChamado.Models;
using SistemaChamado.Repositories;
using SistemaChamado.Utils;

namespace SistemaChamado.Services;

public class ClienteService
{
    private readonly ClienteRepository _clienteRepository;
    private readonly SenhaService _senhaService;

    public ClienteService(ClienteRepository clienteRepository, SenhaService senhaService)
    {
        _clienteRepository = clienteRepository;
        _senhaService = senhaService;
    }

    public ResultadoOperacao Cadastrar(CadastroClienteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome) ||
            string.IsNullOrWhiteSpace(request.CPF) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Senha))
        {
            return ResultadoOperacao.Falha("Preencha todos os campos.");
        }

        if (!Validador.CpfTemFormatoValido(request.CPF))
        {
            return ResultadoOperacao.Falha("CPF deve conter 11 numeros.");
        }

        if (!Validador.EmailTemFormatoValido(request.Email))
        {
            return ResultadoOperacao.Falha("Email invalido.");
        }

        if (request.Senha.Length < 6)
        {
            return ResultadoOperacao.Falha("A senha deve ter no minimo 6 caracteres.");
        }

        if (_clienteRepository.BuscarPorCpf(request.CPF) is not null)
        {
            return ResultadoOperacao.Falha("Ja existe cliente com esse CPF.");
        }

        if (_clienteRepository.BuscarPorEmail(request.Email) is not null)
        {
            return ResultadoOperacao.Falha("Ja existe cliente com esse email.");
        }

        var (hash, salt) = _senhaService.GerarHash(request.Senha);

        var cliente = new Cliente
        {
            Nome = request.Nome.Trim(),
            CPF = request.CPF.Trim(),
            Email = request.Email.Trim(),
            HashSenha = hash,
            SaltSenha = salt
        };

        _clienteRepository.Adicionar(cliente);

        return ResultadoOperacao.Ok("Cliente cadastrado com sucesso.");
    }

    public Cliente? Login(LoginRequest request)
    {
        var cliente = _clienteRepository.BuscarPorEmail(request.Email.Trim());

        if (cliente is null)
        {
            return null;
        }

        var senhaValida = _senhaService.VerificarSenha(
            request.Senha,
            cliente.HashSenha,
            cliente.SaltSenha);

        return senhaValida ? cliente : null;
    }
}
