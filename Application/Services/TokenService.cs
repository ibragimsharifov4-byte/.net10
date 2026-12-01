using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.Interfaces;
using Application.Responses;
using Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Application.Services;

public class TokenService(IConfiguration configuration) : ITokenService
{
    private IConfiguration _configuration = configuration;
    public string CreateToken(User user)
    {
        var claim = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name , user.UserName)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentails = new SigningCredentials(key , SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer : _configuration["Jwt:Issuer"],
            audience : _configuration["Jwt:Audience"],
            claims : claim,
            expires : DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpireMinute"]!)),
            signingCredentials : credentails
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}
