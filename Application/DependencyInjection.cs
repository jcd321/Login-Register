using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;
using MediatR;
using LoginRegisterSystem.Application.Common.Behaviors;

namespace LoginRegisterSystem.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            // Registrar AutoMapper
            services.AddAutoMapper(cfg => cfg.AddProfile<LoginRegisterSystem.Application.Common.Mappings.MappingProfile>());

            // Registrar FluentValidation
            services.AddValidatorsFromAssembly(assembly);

            // Registrar MediatR con el Pipeline Behavior de Validación
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            return services;
        }
    }
}
