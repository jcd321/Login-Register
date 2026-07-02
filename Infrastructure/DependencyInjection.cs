using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LoginRegisterSystem.Application.Common.Interfaces;
using LoginRegisterSystem.Infrastructure.Data;
using LoginRegisterSystem.Infrastructure.Data.Interceptors;
using LoginRegisterSystem.Infrastructure.Security;
using LoginRegisterSystem.Infrastructure.Services;

namespace LoginRegisterSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();

            // Registrar el Interceptor de Auditoría
            services.AddScoped<AuditableEntityInterceptor>();

            // Configurar DbContext con SQLite
            var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Data Source=LoginRegisterDb.db";
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connectionString));

            // Mapear IApplicationDbContext a nuestro DbContext
            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

            // Registrar componentes de seguridad y utilidades
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IJwtTokenProvider, JwtTokenProvider>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            return services;
        }
    }
}
