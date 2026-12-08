using AspNetAssignments.CQRSTemplate.DTO;
using AspNetAssignments.CQRSTemplate.Entity;
using AspNetAssignments.CQRSTemplate.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AspNetAssignments.CQRSTemplate.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IJwtTokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<User> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IJwtTokenService tokenService,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var roleName = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role.Trim();

        var user = new User
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = roleName,
            CreatedAt = DateTime.UtcNow
        };

        var createdResult = await _userManager.CreateAsync(user, request.Password);
        if (!createdResult.Succeeded)
        {
            _logger.LogWarning("Registration failed for {Email}: {@Errors}", request.Email, createdResult.Errors);
            return BadRequest(createdResult.Errors);
        }

        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
            _logger.LogInformation("Created new role {RoleName}", roleName);
        }

        await _userManager.AddToRoleAsync(user, roleName);
        _logger.LogInformation("User {Email} registered with role {RoleName}", user.Email, roleName);

        return Ok(new { Message = $"User {user.Email} is registered with role {roleName}" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            _logger.LogWarning("Failed login attempt for {Email}", request.Email);
            return Unauthorized(new { Message = "Invalid login or password" });
        }

        var roles = await _userManager.GetRolesAsync(user);
        var token = _tokenService.CreateToken(user, roles.ToList());
        var fullName = $"{user.FirstName} {user.LastName}".Trim();

        _logger.LogInformation("User {Email} logged in successfully with roles {@Roles}", user.Email, roles);

        return Ok(new AuthResponse(token, user.Email!, fullName, roles));
    }
}
