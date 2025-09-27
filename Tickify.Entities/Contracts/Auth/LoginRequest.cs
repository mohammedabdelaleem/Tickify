namespace Tickify.Entities.Contracts.Auth;

public record LoginRequest
(
	string Email, 
	string Password
	);