using DigitalMarketing.WebApi.Auth;
using DigitalMarketing.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalMarketing.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly JwtTokenService _jwtTokenService;
    private readonly ILogger<AuthController> _logger;

    // Demo users — replace with real user store / Identity in production
    private static readonly Dictionary<string, (string PasswordHash, string Role, Guid UserId, Guid? ClientId)> _users = new()
    {
        ["admin@demo.com"]  = ("admin123",  "Admin",  Guid.Parse("00000000-0000-0000-0000-000000000001"), null),
        ["staff@demo.com"]  = ("staff123",  "Staff",  Guid.Parse("00000000-0000-0000-0000-000000000002"), null),
        ["client@demo.com"] = ("client123", "Client", Guid.Parse("00000000-0000-0000-0000-000000000003"),
                               Guid.Parse("00000000-0000-0000-0000-000000000010"))
    };

    public AuthController(JwtTokenService jwtTokenService, ILogger<AuthController> logger)
    {
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    /// <summary>Login and receive JWT + refresh token</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!_users.TryGetValue(request.Email, out var user) || user.PasswordHash != request.Password)
            return Unauthorized(new { message = "Invalid email or password." });

        var accessToken  = _jwtTokenService.GenerateAccessToken(user.UserId, request.Email, user.Role, user.ClientId);
        var refreshToken = _jwtTokenService.GenerateRefreshToken(user.UserId);

        _logger.LogInformation("User {Email} logged in successfully", request.Email);
        return Ok(new LoginResponse(accessToken, refreshToken, user.Role, user.UserId));
    }

    /// <summary>Exchange refresh token for new access token</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public IActionResult Refresh([FromBody] RefreshTokenRequest request)
    {
        var (isValid, userId) = _jwtTokenService.ValidateRefreshToken(request.RefreshToken);
        if (!isValid)
            return Unauthorized(new { message = "Invalid or expired refresh token." });

        // Find user by userId for claims — simplified lookup
        var entry = _users.Values.FirstOrDefault(u => u.UserId == userId);
        if (entry == default)
            return Unauthorized(new { message = "User not found." });

        var email = _users.First(kv => kv.Value.UserId == userId).Key;
        var accessToken = _jwtTokenService.GenerateAccessToken(userId, email, entry.Role, entry.ClientId);
        var newRefreshToken = _jwtTokenService.GenerateRefreshToken(userId);

        _jwtTokenService.RevokeRefreshToken(request.RefreshToken);
        return Ok(new LoginResponse(accessToken, newRefreshToken, entry.Role, userId));
    }

    /// <summary>Revoke refresh token (logout)</summary>
    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout([FromBody] LogoutRequest request)
    {
        _jwtTokenService.RevokeRefreshToken(request.RefreshToken);
        return Ok(new { message = "Logged out successfully." });
    }
}
