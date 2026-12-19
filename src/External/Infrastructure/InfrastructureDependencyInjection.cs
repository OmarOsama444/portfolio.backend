using Application.Abstractions;
using Infrastructure.Data;
using Application.Options;
using Infrastructure.Options;
using Infrastructure.Queries;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string dbConnectionString = configuration.GetConnectionString("PortfolioDb")!;
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(dbConnectionString, op => op.MigrationsAssembly(AssemblyRefrence.Assembly)));
        services.AddOptions<MigrationOptions>().Bind(configuration.GetSection("Migration"));
        services.AddOptions<UploadOptions>().Bind(configuration.GetSection("Uploads"));
        services.AddOptions<AdminSeedOptions>().Bind(configuration.GetSection("AdminSeed"));
        services.AddOptions<AppOptions>().Bind(configuration.GetSection("App"));
        services.AddScoped<IUnitOfWork>(x => x.GetRequiredService<AppDbContext>());
        services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        services.AddScoped<IFileService, LocalFileService>();
        services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
        services.AddSingleton<IEmailService, LoggingEmailService>();
        services.AddSingleton<ITokenService, DataProtectionTokenService>();
        services.AddScoped<IBlogQueries, BlogQueries>();
        services.AddSeeders();
        return services;
    }

    /// <summary>Registers every concrete ISeeder in this assembly, so a new seeder only needs to implement the interface.</summary>
    private static void AddSeeders(this IServiceCollection services)
    {
        var seeders = AssemblyRefrence.Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ISeeder).IsAssignableFrom(t));
        foreach (var type in seeders)
            services.AddScoped(typeof(ISeeder), type);
    }
}
