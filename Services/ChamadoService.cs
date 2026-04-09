using SistemaChamado.DTOs;
using SistemaChamado.Models;
using SistemaChamado.Repositories;

namespace SistemaChamado.Services;

public class ChamadoService
{
    private readonly ChamadoRepository _chamadoRepository;
    private readonly ClienteRepository _clienteRepository;
    private readonly SuporteRepository _suporteRepository;

    public ChamadoService(
        ChamadoRepository chamadoRepository,
        ClienteRepository clienteRepository,
        SuporteRepository suporteRepository)
    {
        _chamadoRepository = chamadoRepository;
        _clienteRepository = clienteRepository;
        _suporteRepository = suporteRepository;
    }

    public ResultadoOperacao AbrirChamado(Cliente cliente, AberturaChamadoRequest request)
    {
        if (_clienteRepository.BuscarPorId(cliente.Id) is null)
        {
            return ResultadoOperacao.Falha("Cliente nao encontrado.");
        }

        if (string.IsNullOrWhiteSpace(request.Titulo) || string.IsNullOrWhiteSpace(request.Descricao))
        {
            return ResultadoOperacao.Falha("Titulo e descricao sao obrigatorios.");
        }

        var chamado = new Chamado
        {
            ClienteId = cliente.Id,
            NomeCliente = cliente.Nome,
            EmailCliente = cliente.Email,
            Titulo = request.Titulo.Trim(),
            Descricao = request.Descricao.Trim(),
            Status = StatusChamado.Aberto,
            DataCriacao = DateTime.Now
        };

        _chamadoRepository.Adicionar(chamado);

        return ResultadoOperacao.Ok("Chamado aberto com sucesso.");
    }

    public List<Chamado> ListarPorCliente(Guid clienteId)
    {
        return _chamadoRepository.ListarPorCliente(clienteId);
    }

    public List<Chamado> ListarAbertos()
    {
        return _chamadoRepository.ListarAbertos();
    }

    public List<Chamado> ListarResolvidos()
    {
        return _chamadoRepository.ListarResolvidos();
    }

    public ResultadoOperacao ResolverChamado(Guid chamadoId, Suporte suporte)
    {
        if (_suporteRepository.BuscarPorId(suporte.Id) is null)
        {
            return ResultadoOperacao.Falha("Suporte nao encontrado.");
        }

        var chamado = _chamadoRepository.BuscarPorId(chamadoId);

        if (chamado is null)
        {
            return ResultadoOperacao.Falha("Chamado nao encontrado.");
        }

        if (chamado.Status == StatusChamado.Resolvido)
        {
            return ResultadoOperacao.Falha("Esse chamado ja foi resolvido.");
        }

        chamado.Status = StatusChamado.Resolvido;
        chamado.SuporteId = suporte.Id;
        chamado.ResolvidoPor = suporte.Nome;
        chamado.DataResolucao = DateTime.Now;

        _chamadoRepository.Atualizar(chamado);

        return ResultadoOperacao.Ok("Chamado resolvido com sucesso.");
    }
}
