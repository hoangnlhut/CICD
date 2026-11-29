using System.Data;

namespace DemoCICD.Domain.Abstractions.Dappers.ConnectionFactory
{
    public interface IDbConnectionFactory
    {
        Task<IDbConnection> CreateConnectionAsync();
    }
}
