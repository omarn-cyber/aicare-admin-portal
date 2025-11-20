using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AICare.API.Models;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;

namespace AICare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IUnitOfWork unitOfWork,
        IConfiguration configuration,
        ILogger<AuthController> logger)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        // Find user by username
        var users = await _unitOfWork.Users.FindAsync(u => u.Username == request.Username);
        var user = users.FirstOrDefault();

        if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid username or password" });
        }

        if (!user.IsActive)
        {
            return Unauthorized(new { message = "User account is inactive" });
        }

        // Get user roles
        var roleAssignments = await _unitOfWork.UserRoleAssignments.FindAsync(ra => ra.UserId == user.UserId);
        var roleIds = roleAssignments.Select(ra => ra.RoleId).ToList();
        var roles = new List<string>();

        foreach (var roleId in roleIds)
        {
            var roleList = await _unitOfWork.Roles.FindAsync(r => r.RoleId == roleId);
            var role = roleList.FirstOrDefault();
            if (role != null)
            {
                roles.Add(role.Name);
            }
        }

        // Generate JWT token
        var token = GenerateJwtToken(user, roles.ToArray());
        var refreshToken = Guid.NewGuid().ToString();

        var response = new LoginResponse(
            Token: token,
            RefreshToken: refreshToken,
            ExpiresAt: DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("JwtSettings:ExpirationMinutes")),
            User: new UserInfo(
                UserId: user.UserId,
                Username: user.Username,
                Email: user.Email,
                FullName: user.FullName ?? string.Empty,
                FacilityId: user.FacilityId,
                Roles: roles.ToArray()
            )
        );

        _logger.LogInformation("User {Username} logged in successfully", user.Username);

        return Ok(response);
    }

    [HttpPost("register")]
    public async Task<ActionResult<LoginResponse>> Register([FromBody] RegisterRequest request)
    {
        // Check if username already exists
        var existingUsers = await _unitOfWork.Users.FindAsync(u => u.Username == request.Username);
        if (existingUsers.Any())
        {
            return BadRequest(new { message = "Username already exists" });
        }

        // Check if email already exists
        existingUsers = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
        if (existingUsers.Any())
        {
            return BadRequest(new { message = "Email already exists" });
        }

        // Create new user
        var user = new User
        {
            UserId = Guid.NewGuid(),
            FacilityId = request.FacilityId,
            Username = request.Username,
            Email = request.Email,
            PasswordHash = HashPassword(request.Password),
            FullName = request.FullName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("New user {Username} registered successfully", user.Username);

        // Auto-login after registration
        var token = GenerateJwtToken(user, Array.Empty<string>());
        var refreshToken = Guid.NewGuid().ToString();

        var response = new LoginResponse(
            Token: token,
            RefreshToken: refreshToken,
            ExpiresAt: DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("JwtSettings:ExpirationMinutes")),
            User: new UserInfo(
                UserId: user.UserId,
                Username: user.Username,
                Email: user.Email,
                FullName: user.FullName ?? string.Empty,
                FacilityId: user.FacilityId,
                Roles: Array.Empty<string>()
            )
        );

        return Ok(response);
    }

    private string GenerateJwtToken(User user, string[] roles)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new("FacilityId", user.FacilityId.ToString())
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(jwtSettings.GetValue<int>("ExpirationMinutes")),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string HashPassword(string password)
    {
        // In production, use BCrypt or ASP.NET Core Identity
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    private static bool VerifyPassword(string password, string hash)
    {
        // In production, use BCrypt or ASP.NET Core Identity
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch
        {
            return false;
        }
    }
}
