using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NeptuneEHSS.Application.DTOs;
using NeptuneEHSS.Application.Interfaces;
using NeptuneEHSS.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NeptuneEHSS.Infrastructure.Services;

public class AuthService(UserManager<User> _userManager, RoleManager<Role> _roleManager, IConfiguration _config) : IAuthService
{
   
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto request)
    {
        // 1. Check if user already exists
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            throw new Exception("A user with this email already exists."); // We will wire up global exception handling later

        // 2. Map DTO to Entity
        var user = new User
        {
            UserName = request.Email, // Identity requires a UserName, email is standard
            Email = request.Email,
            FullName = request.FullName,
            IsDemo = request.IsDemo
        };

        // 3. Create the user (Identity automatically hashes the password and generates the salt!)
        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Failed to register user: {errors}");
        }

        // 4. Assign the Role (Ensure the role exists first)
        if (!await _roleManager.RoleExistsAsync(request.Role))
        {
            await _roleManager.CreateAsync(new Role { Name = request.Role });
        }
        await _userManager.AddToRoleAsync(user, request.Role);

        // 5. Generate and return the Token
        return new AuthResponseDto
        {
            AccessToken = GenerateJwtToken(user, request.Role),
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto request)
    {
        // 1. Find the user
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        // 2. Verify Password (Identity securely verifies the hash)
        var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
            throw new UnauthorizedAccessException("Invalid email or password.");

        // 3. Get User Roles
        var roles = await _userManager.GetRolesAsync(user);
        var primaryRole = roles.FirstOrDefault() ?? "User";

        // 4. Generate and return the Token
        return new AuthResponseDto
        {
            AccessToken = GenerateJwtToken(user, primaryRole)
        };
    }

    // --- PRIVATE HELPER METHOD ---
    private string GenerateJwtToken(User user, string role)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "SuperSecretDefaultKeyThatShouldBeChangedInProduction!"));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Role, role),
            new Claim("FullName", user.FullName)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(2), // Token lives for 2 hours
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}