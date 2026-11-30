using Npgsql;

namespace ABAH.Desktop.Data;

/// <summary>One shared connection pool for the sign-in window and the main window.</summary>
internal static class Db
{
    private static NpgsqlDataSource? _source;

    public static NpgsqlDataSource Source
    {
        get
        {
            if (_source is not null) return _source;
            var connection = ConnectionConfig.Resolve()
                ?? throw new InvalidOperationException(ConnectionConfig.MissingMessage);
            return _source = NpgsqlDataSource.Create(connection);
        }
    }
}
