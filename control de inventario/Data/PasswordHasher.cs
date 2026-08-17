using System.Security.Cryptography;

namespace control_de_inventario.Data;

/// <summary>
/// Hash PBKDF2 mínimo para satisfazer la columna password_hash mientras no existe
/// un módulo de autenticación propio. No implementa login todavía.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
}
