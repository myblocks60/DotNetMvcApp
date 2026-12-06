using System.Data;
using Dapper;
using MySqlConnector;

namespace dot_net.Data;

/// <summary>
/// Provides MySQL database connections configured with snake_case Dapper mapping.
/// </summary>
public sealed class DbConnectionFactory
{
    private readonly string _connectionString;

    static DbConnectionFactory()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
    }

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection in configuration or user-secrets.");
    }

    public MySqlConnection CreateConnection() => new(_connectionString);
}
