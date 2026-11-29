using DemoCICD.Domain.Abstractions.Dappers.ConnectionFactory;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace DemoCICD.Infrastructure.Dapper
{
    public sealed class SqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionStrings") 
                ?? throw new Exception("can not get connection string");
        }

        public async Task<IDbConnection> CreateConnectionAsync()
        {
            var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            Console.WriteLine($"CreateConnectionAsync: {Guid.CreateVersion7()}");

            return connection;
        }
    }
}
