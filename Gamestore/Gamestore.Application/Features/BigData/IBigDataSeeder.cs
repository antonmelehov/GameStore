namespace Gamestore.Application.Features.BigData;

public interface IBigDataSeeder
{
    Task SeedAsync(BigDataSeedOptions options, CancellationToken ct = default);
}