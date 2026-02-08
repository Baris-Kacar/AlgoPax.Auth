using AlgoPax.Auth.Domain.Abstractions.ServiceAbstractions;
using AlgoPax.Auth.Domain.Models;
using Shared.Kernel.AlgoPax.Result;

namespace AlgoPax.Auth.Infrastructure.Services;

public class AuthorizeService : IAuthorizeService
{
	public async Task<Result<AuthorizeModel>> AuthorizeAsync()
	{
		return null;
	}
}
