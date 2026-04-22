namespace DigitalMarketing.WebApi.Models;

public record LoginRequest(string Email, string Password);
public record LoginResponse(string AccessToken, string RefreshToken, string Role, Guid UserId);
public record RefreshTokenRequest(string RefreshToken);
public record LogoutRequest(string RefreshToken);
