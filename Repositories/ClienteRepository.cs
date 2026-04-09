using SistemaChamado.Models;

namespace SistemaChamado.Repositories;

public class ClienteRepository : BaseJsonRepository<Cliente>
{
    protected override string NomeArquivo => "clientes.json";

    public void Adicionar(Cliente cliente)
    {
        var clientes = ListarTodos();
        clientes.Add(cliente);
        SalvarTodos(clientes);
    }

    public Cliente? BuscarPorEmail(string email)
    {
        return ListarTodos().FirstOrDefault(cliente =>
            cliente.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public Cliente? BuscarPorCpf(string cpf)
    {
        return ListarTodos().FirstOrDefault(cliente => cliente.CPF == cpf);
    }

    public Cliente? BuscarPorId(Guid id)
    {
        return ListarTodos().FirstOrDefault(cliente => cliente.Id == id);
    }
}
