namespace Shared.Kernel.AlgoPax.Result.ErrorTypes;

public static class Errors
{
    // ============================================================
    // AUTHENTICATION & AUTHORIZATION ERRORS
    // ============================================================

    public static Error ErrorMessage => new(
        "NotAuthenticated",
        ErrorType.Unauthorized,
        "User is not authenticated.");

    public static Error OpenIdRequestFailed => new(
        "OpenIdRequestFailed",
        ErrorType.Conflict,
		"The OpenID Connect request cannot be retrieved.");
}