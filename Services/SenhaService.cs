using System.Security.Cryptography;

namespace SistemaChamado.Services;

public class SenhaService
{
    public (string Hash, string Salt) GerarHash(string senha)
    {
        var saltBytes = RandomNumberGenerator.GetBytes(16);

        using var pbkdf2 = new Rfc2898DeriveBytes(
            senha,
            saltBytes,
            10000,
            HashAlgorithmName.SHA256);

        var hashBytes = pbkdf2.GetBytes(32);

        return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
    }

    public bool VerificarSenha(string senhaDigitada, string hashSalvo, string saltSalvo)
    {
        var saltBytes = Convert.FromBase64String(saltSalvo);

        using var pbkdf2 = new Rfc2898DeriveBytes(
            senhaDigitada,
            saltBytes,
            10000,
            HashAlgorithmName.SHA256);

        var hashBytes = pbkdf2.GetBytes(32);
        var hashDigitado = Convert.ToBase64String(hashBytes);

        return hashDigitado == hashSalvo;
    }
}
