using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;

namespace AlgoPax.Auth.Infrastructure.Seeder.Seeds;

public static class OpenIddictApplicationsSeed
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        await PopulateInternalAppsAsync(scope, cancellationToken);
    }

    private static async ValueTask PopulateInternalAppsAsync(IServiceScope serviceScope, CancellationToken cancellationToken)
    {
        IOpenIddictApplicationManager appManager = serviceScope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        OpenIddictApplicationDescriptor appDescriptor = new()
        {
            ClientId = "test_client",
            ClientSecret = "test_secret",
            ClientType = OpenIddictConstants.ClientTypes.Confidential,
            DisplayName = "App Test",
            RedirectUris = { new Uri("https://localhost:4200/callback") },
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,

                OpenIddictConstants.Permissions.ResponseTypes.Code,

                OpenIddictConstants.Permissions.Prefixes.Scope + "test_scope"
            }
        };

        object? client = await appManager.FindByClientIdAsync(appDescriptor.ClientId, cancellationToken);
        if (client == null)
        {
            await appManager.CreateAsync(appDescriptor, cancellationToken);
        }
        else
        {
            await appManager.UpdateAsync(client, appDescriptor, cancellationToken);
        }
    }
}
