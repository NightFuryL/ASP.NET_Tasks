namespace AspNetAssignments.CQRSTemplate.Features.User.Common.Options;

using System.ComponentModel.DataAnnotations;

public class JwtOptions
{
    public const string SectionName = "JwtSettings";

    [Required]
    [MinLength(32, ErrorMessage = "SecretKey must be longer then 32 symbols")]
    public string SecretKey { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "ExpirationMinutes must be greater than 0")]
    public int ExpirationMinutes { get; set; }
}