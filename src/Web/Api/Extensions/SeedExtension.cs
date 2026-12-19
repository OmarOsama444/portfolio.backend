using Application.Abstractions;

namespace Api.Extensions;

public static class SeedExtension
{
    /// <summary>Runs every registered <see cref="ISeeder"/> one at a time, lowest Order first.</summary>
    public static async Task SeedData(this IApplicationBuilder application)
    {
        using var scope = application.ApplicationServices.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(SeedExtension));
        foreach (var seeder in scope.ServiceProvider.GetServices<ISeeder>().OrderBy(s => s.Order))
        {
            logger.LogInformation("Running seeder {Seeder}", seeder.GetType().Name);
            await seeder.SeedAsync();
        }
    }
}
