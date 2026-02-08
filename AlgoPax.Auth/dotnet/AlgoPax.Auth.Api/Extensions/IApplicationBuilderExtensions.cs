using AlgoPax.Auth.Infrastructure;
using AlgoPax.Auth.Infrastructure.Seeder;

namespace AlgoPax.Auth.Api.Extensions;

public static class IApplicationBuilderExtensions
{
    public static IApplicationBuilder UseSwaggerApplication(this IApplicationBuilder app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(options => // UseSwaggerUI is called only in Development.
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
            options.RoutePrefix = string.Empty;
        });

        return app;
    }

    public async static Task<IApplicationBuilder> DatabaseApplicationBuilder(this IApplicationBuilder app)
    {
        using (var scope = app.ApplicationServices.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreatedAsync();
            await DatabaseSeeder.SeedAsync(scope.ServiceProvider);
        }

        return app;
    }
}
