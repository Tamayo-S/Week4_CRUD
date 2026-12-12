using System;
using System.Security.Cryptography;

public static class PasswordHelper
{
    public static byte[] GenerateSalt()
    {
        return RandomNumberGenerator.GetBytes(16);
    }

    public static byte[] HashPassword(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            600_000,
            HashAlgorithmName.SHA256,
            32
        );
    }

    public static bool VerifyPassword(
        string password,
        byte[] salt,
        byte[] storedHash)
    {
        byte[] computedHash = HashPassword(password, salt);

        return CryptographicOperations.FixedTimeEquals(
            computedHash,
            storedHash
        );
    }
}