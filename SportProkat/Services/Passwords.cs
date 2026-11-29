using System;
using System.Security.Cryptography;
using System.Text;

namespace SportProkat.Services;

public static class Passwords
{
    public static string GetSalt()
    {
        byte[] bytes = new byte[32];
        using (RandomNumberGenerator random = RandomNumberGenerator.Create())
        {
            random.GetBytes(bytes);
        }
        return BitConverter.ToString(bytes).Replace("-", "");
    }

    public static string HashPassword(string password, string salt)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password + salt);
            byte[] hash = sha.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "");
        }
    }

    public static bool Verify(string password, string salt, string savedHash)
    {
        return string.Equals(HashPassword(password, salt), savedHash,
            StringComparison.OrdinalIgnoreCase);
    }
}
