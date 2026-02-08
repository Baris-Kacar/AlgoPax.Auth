namespace AlgoPax.Auth.Application.DTOs.Login.Ouput;

public class LoginOutputDto
{
	public Guid Id { get; set; }
	public string Email { get; set; } = string.Empty;
	public string Username { get; set; } = string.Empty;
}
