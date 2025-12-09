using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class ChatbaseController : ControllerBase
{
    private readonly IConfiguration _config;

    public ChatbaseController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet("token")]
    public IActionResult GetToken()
    {
        var userId = "123";
        var email = "example@example.com";

        var secret = _config["Chatbase:IdentitySecret"];
        var key = Encoding.UTF8.GetBytes(secret);

        var claims = new[]
        {
            new Claim("user_id", userId),
            new Claim("email", email)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256)
        );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(jwt);
    }
}
