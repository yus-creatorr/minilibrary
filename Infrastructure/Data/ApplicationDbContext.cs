using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Infrastructure.Data;

public class ApplicationDbContext
{
    private readonly string _connectionString;

    public ApplicationDbContext(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=Practice;Username=postgres;Password=P7U0O8I9";
    }

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
