using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace NeptuneEHSS.Domain.Entities;

public class User : IdentityUser<int>
{
    [Required, MaxLength(50)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public bool IsDemo { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}