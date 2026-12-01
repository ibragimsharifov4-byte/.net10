using Application.Responses;
using Domain.Filters;
using Application.Interfaces;
using Application.DTOs.GenreDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenreController(IGenreService genreService) : ControllerBase
{
    private readonly IGenreService _service = genreService;
    [Authorize]
    [HttpGet]
    public async Task<PageResponse<List<GenreDto>>> GetGenres([FromQuery] GenreFilter filter)
    {
        return await _service.GetGenres(filter);
    }
    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GenreByIdDto?>> GetGenre(int id)
    {
        return await _service.GetGenre(id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddGenre(CreateGenreDto genreDto)
    {
        return await _service.AddGenre(genreDto);
    }
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateGenre(int id, UpdateGenreDto genreDto)
    {
        return await _service.UpdateGenre(id, genreDto);
    }
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeleteGenre(int id)
    {
        return await _service.DeleteGenre(id);
    }
}
