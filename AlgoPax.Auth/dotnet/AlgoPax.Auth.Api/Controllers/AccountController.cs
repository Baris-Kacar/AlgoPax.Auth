using AlgoPax.Auth.Application.CommandHandlers.Commands.Login;
using AlgoPax.Auth.Application.CommandHandlers.Commands.Register;
using AlgoPax.Auth.Application.DTOs.Login.Ouput;
using AlgoPax.Auth.Application.DTOs.Logout.Output;
using AlgoPax.Auth.Application.DTOs.Register.Output;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Kernel.AlgoPax.MediatR.Abstractions;
using Shared.Kernel.AlgoPax.Result;
using Shared.Kernel.AlgoPax.Result.ErrorTypes;
using System.Security.Claims;

namespace AlgoPax.Auth.Api.Controllers;

public class AccountController(
	IAlgoPaxMediator mediator) : Controller
{

	[HttpPost("register")]
	[AllowAnonymous]
	public async Task<Result<RegisterOutputDto>> Register([FromBody] RegisterCommand request, CancellationToken ct)
	{
		return await mediator.Send(request, ct);
	}

	[HttpPost("login")]
	[AllowAnonymous]
	public async Task<Result<LoginOutputDto>> Login([FromBody] LoginCommand request, CancellationToken ct)
	{
		var result = await mediator.Send(request, ct);

		if (!result.IsSuccess)
		{
			return Errors.ErrorMessage;
		}

		var claims = new List<Claim>
		{
			new Claim(ClaimTypes.NameIdentifier, result.Value!.Id.ToString()),
			new Claim(ClaimTypes.Name, result.Value.Username),
			new Claim(ClaimTypes.Email, result.Value.Email)
		};

		var claimsIdentity = 
			new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

		await HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));

		return result;
	}

	[HttpPost("logout")]
	[AllowAnonymous]
	public async Task<Result<LogoutOutputDto>> Logout()
	{
		await HttpContext.SignOutAsync();

		return new LogoutOutputDto
		{
			IsLoggedOut = true
		};
	}
}
