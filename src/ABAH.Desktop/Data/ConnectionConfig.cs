using System.IO;
using Npgsql;

namespace ABAH.Desktop.Data;

/// <summary>
/// Finds the database connection string. In order:
/// 1. the ABAH_POSTGRES_CONNECTION environment variable (developers),
/// 2. a connection embedded into the EXE at publish time (release build),
/// 3. abah.connection.txt next to the EXE (manual override).
/// Hosted databases such as Supabase always use TLS.
/// </summary>
internal static class ConnectionConfig
{
    private const string Variable = "ABAH_POSTGRES_CONNECTION";
    private const string FileName = "abah.connection.txt";

    public static string Source { get; private set; } = "Not configured";

    public static string? Resolve()
    {
        var value = Environment.GetEnvironmentVariable(Variable);
        if (!string.IsNullOrWhiteSpace(value))
        {
            Source = $"{Variable} environment variable";
            return Secure(value);
        }

        using (var stream = typeof(ConnectionConfig).Assembly.GetManifestResourceStream("abah.connection"))
        {
            if (stream is not null)
            {
                value = new StreamReader(stream).ReadToEnd();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    Source = "Built into this release";
                    return Secure(value);
                }
            }
        }

        var path = Path.Combine(AppContext.BaseDirectory, FileName);
        if (File.Exists(path))
        {
            value = File.ReadAllText(path);
            if (!string.IsNullOrWhiteSpace(value))
            {
                Source = FileName;
                return Secure(value);
            }
        }
        return null;
    }

    public static string MissingMessage =>
        $"ABAH has no database connection. Use the official release EXE, or place {FileName} next to the EXE. See the README.";

    private static string Secure(string value)
    {
        var builder = new NpgsqlConnectionStringBuilder(value.Trim());
        bool local = builder.Host is null or "localhost" or "127.0.0.1" or "::1";
        if (!local && builder.SslMode is SslMode.Disable or SslMode.Allow or SslMode.Prefer)
            builder.SslMode = SslMode.Require;
        if (builder.Timeout < 15) builder.Timeout = 15;
        return builder.ConnectionString;
    }
}
