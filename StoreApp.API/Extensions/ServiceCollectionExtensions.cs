using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using StoreApp.Application.Interfaces;
using StoreApp.Application.Services;
using StoreApp.Domain.Repositories;
using StoreApp.Infrastructure.Data;
using StoreApp.Infrastructure.Repositories;

namespace StoreApp.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductoService, ProductoService>();
        return services;
    }

    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configuración de la base de datos
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly("StoreApp.Infrastructure")
            )
        );

        // Repositorios
        services.AddScoped<IProductoRepository, ProductoRepository>();

        return services;
    }

    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Store App API",
                Version = "v1",
                Description = "API para gestión de productos con arquitectura limpia"
            });
        });

        return services;
    }

    public static IServiceCollection AddCorsConfiguration(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        return services;
    }
}
