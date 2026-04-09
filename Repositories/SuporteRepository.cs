using SistemaChamado.Models;

namespace SistemaChamado.Repositories;

public class SuporteRepository : BaseJsonRepository<Suporte>
{
    protected override string NomeArquivo => "suportes.json";

    public void Adicionar(Suporte suporte)
    {
        var suportes = ListarTodos();
        suportes.Add(suporte);
        SalvarTodos(suportes);
    }

    public Suporte? BuscarPorEmail(string email)
    {
        return ListarTodos().FirstOrDefault(suporte =>
            suporte.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public Suporte? BuscarPorId(Guid id)
    {
        return ListarTodos().FirstOrDefault(suporte => suporte.Id == id);
    }
}
