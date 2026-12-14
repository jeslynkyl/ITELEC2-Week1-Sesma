using System.Security.Cryptography;

namespace Week3_Prototype;

// One place for the hash settings, so creating and checking always match
static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 600_000;

    public static (byte[] Salt, byte[] Hash) Create(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        return (salt, Compute(password, salt));
    }

    public static bool Verify(string password, byte[] salt, byte[] expectedHash)
    {
        return CryptographicOperations.FixedTimeEquals(Compute(password, salt), expectedHash);
    }

    private static byte[] Compute(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
}
