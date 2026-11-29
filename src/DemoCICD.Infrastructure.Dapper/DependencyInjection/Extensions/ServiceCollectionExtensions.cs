
using DemoCICD.Domain.Abstractions.Dappers;
using DemoCICD.Domain.Abstractions.Dappers.ConnectionFactory;
using DemoCICD.Domain.Abstractions.Dappers.Repositories;
using DemoCICD.Domain.Abstractions.Dappers.Repositories.Product;
using DemoCICD.Infrastructure.Dapper.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DemoCICD.Infrastructure.Dapper.DependencyInjection.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureDapper(this IServiceCollection services)
        {
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddTransient<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
            return services;
        }
    }
}
