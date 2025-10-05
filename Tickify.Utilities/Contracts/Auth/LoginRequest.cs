namespace Tickify.Utilities.Contracts.Auth;

public record LoginRequest
(
	string Email, 
	string Password
	);