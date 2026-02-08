using AlgoPax.Auth.Domain.Abstractions.RepositoryAbstractions;
using AlgoPax.Auth.Domain.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AlgoPax.Auth.Infrastructure.Repositories.Register;

public class UserRepository(
	ApplicationDbContext dbContext,
	UserManager<IdentityUser<Guid>> userManager) : IUserRepository
{
	public async Task<UserEntity> CreateUserAsync(string email, string username, string password)
	{
		var userIdentity = new IdentityUser<Guid>
		{
			UserName = username,
			Email = email,
			Id = Guid.NewGuid()
		};

		var result = await userManager.CreateAsync(userIdentity, password);
		if (result.Succeeded)
		{
			var user = new UserEntity
			{
				Id = userIdentity.Id,
				Email = userIdentity.Email,
				Username = userIdentity.UserName,
				CreatedAt = DateTime.UtcNow,
				IsEmailConfirmed = false
			};
			return user;
		}

		return null;
	}

	public async Task<UserEntity> LoginUserAsync(string email, string password)
	{
		var user = await userManager.FindByEmailAsync(email);

		if (user == null)
		{
			return null;
		}

		var isPasswordValid = await userManager.CheckPasswordAsync(user, password);

		if (!isPasswordValid)
		{
			return null;
		}

		return new UserEntity
		{
			Id = user.Id,
			Email = user.Email,
			Username = user.UserName,
			CreatedAt = DateTime.UtcNow,
			IsEmailConfirmed = user.EmailConfirmed
		};
	}
}
