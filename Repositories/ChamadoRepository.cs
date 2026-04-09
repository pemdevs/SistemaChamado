using SistemaChamado.Models;

namespace SistemaChamado.Repositories;

public class ChamadoRepository : BaseJsonRepository<Chamado>
{
    protected override string NomeArquivo => "chamados.json";

    public void Adicionar(Chamado chamado)
    {
        var chamados = ListarTodos();
        chamados.Add(chamado);
        SalvarTodos(chamados);
    }

    public Chamado? BuscarPorId(Guid id)
    {
        return ListarTodos().FirstOrDefault(chamado => chamado.Id == id);
    }

    public List<Chamado> ListarPorCliente(Guid clienteId)
    {
        return ListarTodos()
            .Where(chamado => chamado.ClienteId == clienteId)
            .ToList();
    }

    public List<Chamado> ListarAbertos()
    {
        return ListarTodos()
            .Where(chamado => chamado.Status == StatusChamado.Aberto)
            .ToList();
    }

    public List<Chamado> ListarResolvidos()
    {
        return ListarTodos()
            .Where(chamado => chamado.Status == StatusChamado.Resolvido)
            .ToList();
    }

    public void Atualizar(Chamado chamadoAtualizado)
    {
        var chamados = ListarTodos();
        var indice = chamados.FindIndex(chamado => chamado.Id == chamadoAtualizado.Id);

        if (indice == -1)
        {
            return;
        }

        chamados[indice] = chamadoAtualizado;
        SalvarTodos(chamados);
    }
}
