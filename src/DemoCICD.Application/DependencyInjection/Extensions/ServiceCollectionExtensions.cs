using DemoCICD.Application.Behaviors;
using DemoCICD.Application.Mappers;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DemoCICD.Application.DependencyInjection.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddConfigureMediatR(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AssemblyReference).Assembly))
                 //.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationDefaultBehavior<,>))
                 .AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationPipeLineBehavior<,>))
                 .AddScoped(typeof(IPipelineBehavior<,>), typeof(PerformancePipelineBehavior<,>))
                 .AddScoped(typeof(IPipelineBehavior<,>), typeof(TransactionPipelineBehavior<,>))
                 .AddScoped(typeof(IPipelineBehavior<,>), typeof(TracingPipelineBehavior<,>))
                 .AddValidatorsFromAssembly(Contract.AssemblyReference.Assembly, includeInternalTypes: true);
            return services;
        }

        public static IServiceCollection AddConfigureAutoMapper(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(ServiceProfile));
            return services;
        }
    }
}
