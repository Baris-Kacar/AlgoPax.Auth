using AlgoPax.Auth.Infrastructure.Seeder.Seeds;

namespace AlgoPax.Auth.Infrastructure.Seeder;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        await OpenIddictApplicationsSeed.SeedAsync(serviceProvider, cancellationToken);
    }
}
