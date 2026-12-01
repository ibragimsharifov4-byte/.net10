using Application.DTOs.UserDtos;
using Application.Services;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TokenController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly TokenService _tokenService;
    private readonly PasswordHasher<User> _hasher = new();

    public TokenController(AppDbContext appDb , TokenService token)
    {
        _dbContext = appDb;
        _tokenService = token;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(UserDto dto)
    {
        if(!string.IsNullOrWhiteSpace(dto.UserName) 
        || string.IsNullOrWhiteSpace(dto.PasswordHash))
        {
            return BadRequest(new {message = "Username и Password обязательны"});
        }

        var exsists = await _dbContext.Users.AnyAsync(x => x.UserName == dto.UserName);
        if(exsists)
        {
            return Conflict(new {message = "Такой пользователь уже существует"});
        }

        var user = new User{UserName = dto.UserName};
        user.PasswordHash = _hasher.HashPassword(user , dto.PasswordHash);

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        return Ok(new {message = "Регистрация прошла успешно"});
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login(UserDto userDto)
    {
        if(!string.IsNullOrWhiteSpace(userDto.UserName)
        || string.IsNullOrWhiteSpace(userDto.PasswordHash))
        {
            return BadRequest(new{ message = "Username и Password обязательны"});
        }

        var excist = await _dbContext.Users.AnyAsync(x => x.UserName == userDto.UserName);
        if(excist)
        {
            return Conflict(new {message = "Такой пользователь уже существует"});
        }

        var user = new User{UserName = userDto.UserName};
        user.PasswordHash = _hasher.HashPassword(user , userDto.PasswordHash);

        _dbContext.Add(user);
        await _dbContext.SaveChangesAsync();

        return Ok(new {message = "Регистрация прошла успешно"});
    }
}
