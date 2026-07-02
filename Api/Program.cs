using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using LoginRegisterSystem.Application;
using LoginRegisterSystem.Infrastructure;
using LoginRegisterSystem.Infrastructure.Data;
using LoginRegisterSystem.Application.Common.Interfaces;
using LoginRegisterSystem.Domain.Entities;
using LoginRegisterSystem.Api.Middlewares;
using System;
using System.Text;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar servicios de las capas Application e Infrastructure
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// 2. Configurar Autenticación JWT
var secretKey = builder.Configuration["JwtSettings:SecretKey"] ?? "SecretKeyDePruebasAltamenteSeguraDeMasDeTreintaYDosBytes!!12345";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "LoginRegisterApi",
        ValidAudience = builder.Configuration["JwtSettings:Audience"] ?? "LoginRegisterClient",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

// 3. Configurar CORS (Para comunicar con Angular)
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();

// 4. Configurar Swagger con Soporte para Autorización JWT Bearer
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Sistema de Login y Registro API", 
        Version = "v1",
        Description = "API REST corporativa para autenticación, autorización y auditoría de usuarios."
    });

    // Añadir definición de seguridad JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Autenticación JWT usando el esquema Bearer. Ejemplo: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", document),
            new List<string>()
        }
    });
});

var app = builder.Build();

// 5. Middleware global de manejo de excepciones
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 6. Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Login y Registro API v1");
    });
}

app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 7. Aplicar migraciones y Sembrar datos de prueba automáticamente al arrancar
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        // Aplicar migraciones pendientes si existen
        await context.Database.MigrateAsync();

        // Sembrar datos de prueba si la base de datos está vacía
        if (!await context.Users.AnyAsync())
        {
            var passwordHasher = services.GetRequiredService<IPasswordHasher>();

            // Crear Usuario Administrador de pruebas
            var (adminHash, adminSalt) = passwordHasher.HashPassword("Admin123!");
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@sistema.com",
                PasswordHash = adminHash,
                Salt = adminSalt,
                FullName = "Administrador del Sistema",
                Role = "Administrator",
                IsActive = true
            };
            context.Users.Add(adminUser);

            // Sembrar 20 usuarios de prueba para demostrar paginación y búsqueda
            for (int i = 1; i <= 20; i++)
            {
                var (userHash, userSalt) = passwordHasher.HashPassword($"Pass1234!");
                var standardUser = new User
                {
                    Username = $"usuario{i}",
                    Email = $"usuario{i}@sistema.com",
                    PasswordHash = userHash,
                    Salt = userSalt,
                    FullName = $"Usuario de Prueba {i}",
                    Role = "User",
                    IsActive = i % 4 != 0 // Hacer algunos inactivos
                };
                context.Users.Add(standardUser);
            }

            // Cambiar temporalmente el identificador para guardar auditoría como "Sistema"
            await context.SaveChangesAsync();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al inicializar o sembrar la base de datos.");
    }
}

app.Run();
