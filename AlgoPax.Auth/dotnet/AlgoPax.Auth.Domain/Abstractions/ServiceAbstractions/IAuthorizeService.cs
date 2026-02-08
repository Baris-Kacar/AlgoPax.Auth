using AlgoPax.Auth.Domain.Models;
using Shared.Kernel.AlgoPax.Result;

namespace AlgoPax.Auth.Domain.Abstractions.ServiceAbstractions;

public interface IAuthorizeService
{
	Task<Result<AuthorizeModel>> AuthorizeAsync();
}
