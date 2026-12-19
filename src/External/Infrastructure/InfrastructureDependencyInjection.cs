using Application.Abstractions;
using Infrastructure.Data;
using Infrastructure.Options;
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
        services.AddScoped<IUnitOfWork>(x => x.GetRequiredService<AppDbContext>());
        services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        services.AddScoped<IFileService, LocalFileService>();
        services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
        return services;
    }
}
