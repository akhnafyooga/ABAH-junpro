using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ABAH.Desktop.Models;
using Npgsql;

namespace ABAH.Desktop.Data;

/// <summary>
/// Sign-up and sign-in. The password is hashed here with PBKDF2-SHA256 and a random
/// salt, then only the hash goes to the database functions abah_sign_up / abah_sign_in.
/// The app's database login cannot read the accounts table itself.
/// </summary>
internal sealed partial class AccountService(NpgsqlDataSource dataSource)
{
    public const int MinPasswordLength = 8;
    private const int Iterations = 210_000;
    private const int SaltBytes = 16;
    private const int HashBytes = 32;

    [GeneratedRegex("^[a-z0-9._]{3,32}$")]
    private static partial Regex UsernamePattern();

    public static string NormalizeUsername(string username) => username.Trim().ToLowerInvariant();

    public static void Validate(string username, string displayName, string password, string confirm)
    {
        if (!UsernamePattern().IsMatch(NormalizeUsername(username)))
            throw new ArgumentException("Username must be 3 to 32 characters: letters, numbers, dots or underscores.");
        if (string.IsNullOrWhiteSpace(displayName) || displayName.Trim().Length > 80)
            throw new ArgumentException("Enter your name or your waste bank's name (up to 80 characters).");
        if (password.Length < MinPasswordLength)
            throw new ArgumentException($"Password must be at least {MinPasswordLength} characters.");
        if (password != confirm)
            throw new ArgumentException("The two passwords don't match.");
    }

    public async Task<Session> SignUpAsync(string username, string displayName, AccountRole role, string password, string confirm)
    {
        Validate(username, displayName, password, confirm);
        var salt = RandomNumberGenerator.GetBytes(SaltBytes);
        await using var command = dataSource.CreateCommand(
            "SELECT account_id, display_name, role, collector_id FROM abah_sign_up(@u, @n, @r, @s, @h)");
        command.Parameters.AddWithValue("u", NormalizeUsername(username));
        command.Parameters.AddWithValue("n", displayName.Trim());
        command.Parameters.AddWithValue("r", role.ToString());
        command.Parameters.AddWithValue("s", salt);
        command.Parameters.AddWithValue("h", Hash(password, salt));
        try
        {
            return await ReadSessionAsync(command)
                ?? throw new InvalidOperationException("The account could not be created. Try again.");
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new InvalidOperationException("That username is already taken. Choose another one.");
        }
    }

    public async Task<Session> SignInAsync(string username, string password)
    {
        const string wrong = "Username or password is incorrect.";
        if (string.IsNullOrWhiteSpace(username) || password.Length == 0) throw new ArgumentException(wrong);
        var user = NormalizeUsername(username);

        await using var saltCommand = dataSource.CreateCommand("SELECT abah_password_salt(@u)");
        saltCommand.Parameters.AddWithValue("u", user);
        if (await saltCommand.ExecuteScalarAsync() is not byte[] salt) throw new ArgumentException(wrong);

        await using var command = dataSource.CreateCommand(
            "SELECT account_id, display_name, role, collector_id FROM abah_sign_in(@u, @h)");
        command.Parameters.AddWithValue("u", user);
        command.Parameters.AddWithValue("h", Hash(password, salt));
        return await ReadSessionAsync(command) ?? throw new ArgumentException(wrong);
    }

    private static byte[] Hash(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, Iterations, HashAlgorithmName.SHA256, HashBytes);

    private static async Task<Session?> ReadSessionAsync(NpgsqlCommand command)
    {
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;
        var role = Enum.Parse<AccountRole>(reader.GetString(2));
        int collector = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
        return Session.ForAccount(reader.GetInt32(0), reader.GetString(1), role, collector);
    }
}
