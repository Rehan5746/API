using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NeptuneEHSS.Application.DTOs;

public class RegisterDto
{
    [Required, MaxLength(50)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(50)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DefaultValue(false)]
    public bool IsDemo { get; set; } = false;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    // We take a string for the Role instead of an ID, so the frontend can just send "Admin" or "User"
    [Required]
    public string Role { get; set; } = "User";
}