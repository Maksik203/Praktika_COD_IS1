using System.Security.Cryptography;
using System.Text;

namespace LibraryApp.Services;

internal static class PasswordService
{
    public static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }

    public static bool VerifyPassword(string password, string storedHash)
    {
        var computed = HashPassword(password);
        return string.Equals(computed, storedHash, StringComparison.OrdinalIgnoreCase);
    }
}







