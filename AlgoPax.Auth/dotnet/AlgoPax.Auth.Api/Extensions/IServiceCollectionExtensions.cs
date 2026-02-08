using AlgoPax.Auth.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Quartz;

namespace AlgoPax.Auth.Api.Extensions;

public static class IServiceCollectionExtensions
{
	public static IServiceCollection AddApiServices(this IServiceCollection services)
	{
		services
			.AddQuartzServices()
			.AddControllersServices()
			.AddCorsServices()
			.AddOpenIdDictServices()
			.AddSwaggerServices()
			.AddOpenApiServices()
			.AddAuthenticationServices();
		return services;
	}

	private static IServiceCollection AddQuartzServices(this IServiceCollection services)
	{
		services.AddQuartz(options =>
		{
			options.UseSimpleTypeLoader();
			options.UseInMemoryStore();
		});

		services.AddQuartzHostedService(options =>
		{
			options.WaitForJobsToComplete = true;
		});

		return services;
	}

	private static IServiceCollection AddCorsServices(this IServiceCollection services)
	{
		services.AddCors(options =>
		{
			options.AddPolicy("AllowAngular", policy =>
			{
				policy.WithOrigins("https://localhost:4200")
					  .AllowAnyMethod()
					  .AllowAnyHeader()
					  .AllowCredentials();
			});

			options.AddPolicy("Production", builder =>
			{
				builder
					.WithOrigins(
						"https://localhost:4001",
						"https://localhost:5001",
						"https://yourdomain.com")
					.AllowAnyMethod()
					.AllowAnyHeader()
					.AllowCredentials(); // Wichtig für Cookies!
			});
		});

		return services;
	}

	private static IServiceCollection AddOpenIdDictServices(this IServiceCollection services)
	{
		services.AddOpenIddict()
			.AddCore(coreOptions =>
			{
				coreOptions.UseEntityFrameworkCore()
									  .UseDbContext<ApplicationDbContext>()
									  .ReplaceDefaultEntities<Guid>();
			})
			.AddClient(options =>
			{
				options.AllowAuthorizationCodeFlow();

				options.AddDevelopmentEncryptionCertificate()
					   .AddDevelopmentSigningCertificate();

				options.UseAspNetCore()
					   .EnableRedirectionEndpointPassthrough();

				options.UseSystemNetHttp()
					.SetProductInformation(typeof(Program).Assembly);

				options.UseWebProviders()
					   .AddGitHub(options =>
					   {
						   options.SetClientId("c4ade52327b01ddacff3")
								.SetClientSecret("da6bed851b75e317bf6b2cb67013679d9467c122")
								.SetRedirectUri("callback/login/github");
					   });
			})
			.AddServer(options =>
			{
				options
					.AllowAuthorizationCodeFlow()
					.RequireProofKeyForCodeExchange();

				options.SetTokenEndpointUris("token")
						.SetAuthorizationEndpointUris("authorize");

				// Encryption and signing of tokens
				options
					  .AddDevelopmentEncryptionCertificate()
					  .AddDevelopmentSigningCertificate();

				// Register the ASP.NET Core host and configure the ASP.NET Core options.
				options.UseAspNetCore()
						 .EnableTokenEndpointPassthrough()
						 .EnableAuthorizationEndpointPassthrough();

			})
			.AddValidation(options =>
			{
				options.UseLocalServer();
				options.UseAspNetCore();
			});
		return services;
	}

	private static IServiceCollection AddAuthenticationServices(this IServiceCollection services)
	{
		services.AddAuthorization()
			.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
			.AddCookie();
		return services;
	}

	private static IServiceCollection AddOpenApiServices(this IServiceCollection services)
	{
		// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
		services.AddOpenApi();
		services.AddOpenApiDocument();
		return services;
	}

	private static IServiceCollection AddControllersServices(this IServiceCollection services)
	{
		services.AddControllers();
		return services;
	}

	private static IServiceCollection AddSwaggerServices(this IServiceCollection services)
	{
		services.AddEndpointsApiExplorer();
		services.AddSwaggerGen();
		return services;
	}
}