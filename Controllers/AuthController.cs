using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginModel model)
    {
        // Utilisateurs en dur (pour le TP - tu peux les mettre dans Mongo plus tard)
        if (model.Username == "admin" && model.Password == "admin123")
        {
            var claims = new[] { new Claim(ClaimTypes.Role, "admin") };
            var token = GenerateJwtToken(claims);
            return Ok(new { token });
        }

        if (model.Username == "user" && model.Password == "user123")
        {
            var claims = new[] { new Claim(ClaimTypes.Role, "user") };
            var token = GenerateJwtToken(claims);
            return Ok(new { token });
        }

        return Unauthorized(new { message = "Identifiants invalides" });
    }

    private string GenerateJwtToken(Claim[] claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}