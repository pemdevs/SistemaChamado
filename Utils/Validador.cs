using System.Net.Mail;
using System.Text.RegularExpressions;

namespace SistemaChamado.Utils;

public static class Validador
{
    public static bool CpfTemFormatoValido(string cpf)
    {
        return Regex.IsMatch(cpf ?? string.Empty, @"^\d{11}$");
    }

    public static bool EmailTemFormatoValido(string email)
    {
        try
        {
            var endereco = new MailAddress(email);
            return endereco.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
