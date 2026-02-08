namespace AlgoPax.Auth.Domain.Models;

public class AuthorizeModel
{
	public string Code { get; set; } = string.Empty;
	public string State { get; set; } = string.Empty;
	public string RedirectUri { get; set; } = string.Empty;
}
