using AlgoPax.Auth.Application.DTOs.Authorize.Output;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using Shared.Kernel.AlgoPax.MediatR.Abstractions;
using Shared.Kernel.AlgoPax.Result;
using Shared.Kernel.AlgoPax.Result.ErrorTypes;
using System.Security.Claims;

namespace AlgoPax.Auth.Api.Controllers;

public class AuthorizeController(IAlgoPaxMediator mediator) : Controller
{
	[HttpGet("authorize")]
	[HttpPost("authorize")]
	public async Task<IActionResult> Authorize()
	{
		var request = HttpContext.GetOpenIddictServerRequest() ??
			throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

		// Retrieve the user principal stored in the authentication cookie.
		var result = await HttpContext
			.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

		if (request.IsAuthorizationCodeFlow())
		{
			if (!result.Succeeded)
			{
				if (Request.Headers.Accept.Any(h => h?.Contains("application/json") == true))
				{
					return Unauthorized(new
					{
						error = "login_required",
						error_description = "User Authentication is required",
						login_url = Url.Action("Login", "Account", new
						{
							returnUrl = Request.PathBase + Request.Path + QueryString.Create(
								Request.HasFormContentType ? Request.Form.ToList() : Request.Query.ToList())
						})
					});
				}

				return Challenge(
					authenticationSchemes: CookieAuthenticationDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties
					{
						RedirectUri = Request.PathBase + Request.Path + QueryString.Create(
							Request.HasFormContentType ? Request.Form.ToList() : Request.Query.ToList())
					});
			}
			var claims = new List<Claim>
			{
				// 'subject' claim which is required
				new Claim(
					OpenIddictConstants.Claims.Subject,
					result.Principal.Identity.Name),
				new Claim("some claim", "some value")
					.SetDestinations(OpenIddictConstants.Destinations.AccessToken)
			};

			var claimsIdentity = new ClaimsIdentity(claims, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

			var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

			// Set requested scopes (this is not done automatically)
			claimsPrincipal.SetScopes(request.GetScopes());

			// Signing in with the OpenIddict authentiction scheme trigger OpenIddict to issue a code (which can be exchanged for an access token)
			return SignIn(claimsPrincipal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
		}

		return BadRequest();
	}
}
