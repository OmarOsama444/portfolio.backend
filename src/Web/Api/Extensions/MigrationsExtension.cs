using Infrastructure.Data;
using Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Api.Extensions;

public static class MigrationsExtension
{
    public static async Task AddMigrations(this IApplicationBuilder application)
    {
        using var scope = application.ApplicationServices.CreateScope();
        var migrationOptions = scope.ServiceProvider.GetRequiredService<IOptions<MigrationOptions>>().Value;
        if (migrationOptions.DatabaseOnStartup)
        {
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
        }
    }
}
