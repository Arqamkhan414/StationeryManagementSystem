using System.Text.RegularExpressions;
using BCrypt.Net;

namespace StationeryManagementSystem.Helpers;

public static class PasswordHelper
{
    private static readonly Regex BcryptRegex = new Regex(
        @"^\$2[aby]\$\d{2}\$[./A-Za-z0-9]{53}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant
    );

    /// <summary>
    /// Generates a BCrypt hash for the provided plain-text password.
    /// </summary>
    /// <param name="plainPassword">The plain-text password to hash.</param>
    /// <param name="workFactor">Optional work factor (salt rounds). Default is 12.</param>
    /// <returns>BCrypt hashed password string.</returns>
    public static string GenerateHash(string plainPassword, int workFactor = 12)
    {
        if (string.IsNullOrWhiteSpace(plainPassword))
            throw new ArgumentException("Password must not be null, empty, or whitespace.", nameof(plainPassword));

        // Ensure work factor is within valid range
        workFactor = Math.Clamp(workFactor, 4, 31);

        return BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor);
    }

    /// <summary>
    /// Validates whether the provided string looks like a valid BCrypt hash.
    /// Accepts prefixes $2a$, $2b$, $2y` and exact length 60.
    /// </summary>
    public static bool IsValidBCryptHash(string? hash)
    {
        if (string.IsNullOrEmpty(hash))
            return false;

        // Quick length check
        if (hash.Length != 60)
            return false;

        // Quick prefix check
        if (!hash.StartsWith("$2a$") &&
            !hash.StartsWith("$2b$") &&
            !hash.StartsWith("$2y$"))
            return false;

        // Detailed regex validation
        return BcryptRegex.IsMatch(hash);
    }

    /// <summary>
    /// Verify if plain password matches the BCrypt hash
    /// </summary>
    public static bool VerifyPassword(string plainPassword, string hash)
    {
        if (string.IsNullOrWhiteSpace(plainPassword) || string.IsNullOrWhiteSpace(hash))
            return false;

        try
        {
            return BCrypt.Net.BCrypt.Verify(plainPassword, hash);
        }
        catch
        {
            return false;
        }
    }
}