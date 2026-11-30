using Dapper;
using DemoCICD.Contract.Enumerations;
using DemoCICD.Contract.Services.V2.Product;
using DemoCICD.Contract.Shared;
using DemoCICD.Domain.Abstractions.Dappers.ConnectionFactory;
using DemoCICD.Domain.Abstractions.Dappers.Repositories.Product;
using DemoCICD.Domain.Entities;
using System.Globalization;
using System.Linq.Expressions;
using static Dapper.SqlMapper;

namespace DemoCICD.Infrastructure.Dapper.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public ProductRepository(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task<int> AddAsync(Product entity)
        {
            var sql = "INSERT INTO Product (Id, Name, Price, Description) VALUES (@Id, @Name, @Price, @Description)";

            using (var connection = await _dbConnectionFactory.CreateConnectionAsync())
            {
                var result = await connection.ExecuteAsync(sql, entity);
                return result;
            }
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            var sql = "DELETE FROM Product WHERE Id = @Id";

            using (var connection = await _dbConnectionFactory.CreateConnectionAsync())
            {
                var result = await connection.ExecuteAsync(sql, new { Id = id });
                return result;
            }
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync()
        {


            var sql = "SELECT Id, Name, Price, Description FROM Product";

            using (var connection = await _dbConnectionFactory.CreateConnectionAsync())
            {
                var result = await connection.QueryAsync<Product>(sql);
                return result.ToList();
            }
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync(Query.GetProductsQuery request)
        {
            #region build query
            var sql = string.IsNullOrWhiteSpace(request.searchTerm)
                   ? @$"SELECT * FROM {nameof(Domain.Entities.Product)} ORDER BY "
                   : @$"SELECT * FROM {nameof(Domain.Entities.Product)}
                        WHERE {nameof(Domain.Entities.Product.Name)} LIKE '%{request.searchTerm}%'
                        OR {nameof(Domain.Entities.Product.Description)} LIKE '%{request.searchTerm}%' ORDER BY ";

            if (request.sortColumnAndOrder.Any())
            {
                foreach (var item in request.sortColumnAndOrder)
                    sql += item.Value == SortOrder.Descending
                        ? $"{item.Key} DESC, "
                        : $"{item.Key} ASC, ";
            }
            else
            {
                string getProperty = request.sortColumn?.ToLower(CultureInfo.CurrentCulture) switch
                {
                    "name" => "Name",
                    "price" => "Price",
                    "description" => "Description",
                    _ => "Id"
                    // _ => product => product.CreatedDate // Default Sort Descending on CreatedDate column
                };

                sql += request.sortOrder == SortOrder.Descending
                        ? $"{getProperty} DESC, "
                        : $"{getProperty} ASC, ";
            }

            sql = sql.Remove(sql.Length - 2);

            sql += $" OFFSET {(request.pageIndex - 1) * request.pageSize} ROWS FETCH NEXT {request.pageSize} ROWS ONLY";
            #endregion

            using (var connection = await _dbConnectionFactory.CreateConnectionAsync())
            {
                var result = await connection.QueryAsync<Product>(sql);
                return result.ToList();
            }
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            var sql = "SELECT Id, Name, Price, Description  FROM Product WHERE Id = @Id";

            using (var connection = await _dbConnectionFactory.CreateConnectionAsync())
            {
                var result = await connection.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
                return result;
            }
        }

        public async Task<int> UpdateAsync(Product entity)
        {
            var sql = "UPDATE Product SET Name = @Name, Price = @Price, Description = @Description WHERE Id = @Id";

            using (var connection = await _dbConnectionFactory.CreateConnectionAsync())
            {
                var result = await connection.ExecuteAsync(sql, entity);
                return result;
            }
        }
    }
}
