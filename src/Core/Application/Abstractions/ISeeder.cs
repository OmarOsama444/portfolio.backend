namespace Application.Abstractions;

/// <summary>
/// Startup data seeder. Implementations are discovered by reflection and run one by one, lowest <see cref="Order"/> first.
/// Each seeder must be idempotent: check whether its data exists before inserting.
/// </summary>
public interface ISeeder
{
    int Order { get; }
    Task SeedAsync(CancellationToken cancellationToken = default);
}
