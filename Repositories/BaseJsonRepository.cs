using System.Text.Json;

namespace SistemaChamado.Repositories;

public abstract class BaseJsonRepository<T> where T : class
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    protected abstract string NomeArquivo { get; }

    protected string CaminhoCompleto
    {
        get
        {
            var pastaData = Path.Combine(AppContext.BaseDirectory, "Data");
            Directory.CreateDirectory(pastaData);
            return Path.Combine(pastaData, NomeArquivo);
        }
    }

    public List<T> ListarTodos()
    {
        if (!File.Exists(CaminhoCompleto))
        {
            SalvarTodos(new List<T>());
        }

        var json = File.ReadAllText(CaminhoCompleto);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<T>();
        }

        return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
    }

    public void SalvarTodos(List<T> registros)
    {
        var json = JsonSerializer.Serialize(registros, _jsonOptions);
        File.WriteAllText(CaminhoCompleto, json);
    }
}
