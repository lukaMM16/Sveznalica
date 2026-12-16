using System;
using System.Security.Cryptography;
using System.Text;

public static class PasswordHelper
{
    private const int Iterations = 600000;
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const string Prefix = "pbkdf2-sha256";

    public static string Hash(string password)
    {
        var salt = new byte[SaltSize];
        using (var rng = RandomNumberGenerator.Create())
            rng.GetBytes(salt);
        var key = Derive(password, salt, Iterations);
        return string.Join("$", Prefix, Iterations.ToString(),
            Convert.ToBase64String(salt), Convert.ToBase64String(key));
    }

    public static bool Verify(string password, string storedHash, out bool needsUpgrade)
    {
        needsUpgrade = false;
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            return false;

        // Support existing local development accounts during migration.
        if (storedHash.Length == 64 && storedHash.IndexOf('$') < 0)
        {
            using (var sha = SHA256.Create())
            {
                var oldHash = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(password)))
                    .Replace("-", "").ToLowerInvariant();
                bool valid = FixedTimeEquals(Encoding.ASCII.GetBytes(oldHash), Encoding.ASCII.GetBytes(storedHash.ToLowerInvariant()));
                needsUpgrade = valid;
                return valid;
            }
        }

        var parts = storedHash.Split('$');
        int iterations;
        if (parts.Length != 4 || parts[0] != Prefix ||
            !int.TryParse(parts[1], out iterations) || iterations < 10000 || iterations > 2000000)
            return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            if (salt.Length != SaltSize || expected.Length != KeySize)
                return false;
            bool valid = FixedTimeEquals(Derive(password, salt, iterations), expected);
            needsUpgrade = valid && iterations < Iterations;
            return valid;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] Derive(string password, byte[] salt, int iterations)
    {
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            return pbkdf2.GetBytes(KeySize);
    }

    private static bool FixedTimeEquals(byte[] left, byte[] right)
    {
        if (left.Length != right.Length) return false;
        int difference = 0;
        for (int i = 0; i < left.Length; i++)
            difference |= left[i] ^ right[i];
        return difference == 0;
    }
}
