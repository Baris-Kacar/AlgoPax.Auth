using AlgoPax.Auth.Domain.Entities;

namespace AlgoPax.Auth.Domain.Abstractions.RepositoryAbstractions;

public interface IUserRepository
{
	Task<UserEntity> CreateUserAsync(string email, string username, string password);
	Task<UserEntity> LoginUserAsync(string email, string password);
}
