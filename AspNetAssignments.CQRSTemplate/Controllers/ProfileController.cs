using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AspNetAssignments.CQRSTemplate.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ProfileController : ControllerBase
{
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(ILogger<ProfileController> logger)
    {
        _logger = logger;
    }

    [HttpGet("me")]
    public IActionResult GetMyProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = User.FindFirstValue(ClaimTypes.Email);
        var fullName = User.FindFirstValue("FullName");
        var roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value);

        _logger.LogInformation("User {Email} accessed profile", email);

        return Ok(new { Id = userId, Email = email, FullName = fullName, Roles = roles });
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminStats()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        _logger.LogInformation("Admin {Email} accessed admin dashboard", email);

        return Ok(new { SecretData = "Secret data" });
    }
}
