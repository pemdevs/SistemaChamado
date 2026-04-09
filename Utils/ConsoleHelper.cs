namespace SistemaChamado.Utils;

public static class ConsoleHelper
{
    public static void ExibirCabecalho(string titulo)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 70));
        Console.WriteLine(titulo);
        Console.WriteLine(new string('=', 70));
    }

    public static string LerObrigatorio(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            var valor = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                return valor.Trim();
            }

            ExibirErro("Esse campo e obrigatorio.");
        }
    }

    public static void ExibirErro(string mensagem)
    {
        Console.WriteLine($"[ERRO] {mensagem}");
    }

    public static void ExibirSucesso(string mensagem)
    {
        Console.WriteLine($"[OK] {mensagem}");
    }

    public static void ExibirAviso(string mensagem)
    {
        Console.WriteLine($"[AVISO] {mensagem}");
    }
}
