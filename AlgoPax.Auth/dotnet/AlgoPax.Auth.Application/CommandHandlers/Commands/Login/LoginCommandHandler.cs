using AlgoPax.Auth.Application.DTOs.Login.Ouput;
using AlgoPax.Auth.Domain.Abstractions.RepositoryAbstractions;
using AlgoPax.Auth.Domain.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Shared.Kernel.AlgoPax.Mapper.Abstractions;
using Shared.Kernel.AlgoPax.MediatR.Abstractions;
using Shared.Kernel.AlgoPax.Result;
using System.Security.Claims;

namespace AlgoPax.Auth.Application.CommandHandlers.Commands.Login;

public class LoginCommandHandler(
	IAlgoPaxMapper mapper, 
	IUserRepository userRepository) : IAlgoPaxRequestHandler<LoginCommand, Result<LoginOutputDto>>
{
	public async Task<Result<LoginOutputDto>> HandleAsync(LoginCommand request, CancellationToken cancellationToken)
	{
		var result = await userRepository
			.LoginUserAsync(request.email, request.password);
		var user = mapper.Map<UserEntity, LoginOutputDto>(result);

		var claims = new List<Claim>
		{
			new Claim(ClaimTypes.Email, request.email)
		};

		var claimsIdentity = new ClaimsIdentity(
			claims,
			CookieAuthenticationDefaults.AuthenticationScheme);

		return user;
	}
}
