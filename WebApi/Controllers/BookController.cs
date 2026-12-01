using Application.Responses;
using Domain.Filters;
using Application.Interfaces;
using Application.DTOs.BookDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController(IBookService apiBookService) : ControllerBase
{
    private readonly IBookService _service = apiBookService;
    [Authorize]
    [HttpGet]
    public async Task<PageResponse<List<BookDto>>> GetBooks([FromQuery] BookFilter filter)
    {
        return await _service.GetBooks(filter);
    }
    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<ApiResponse<BookByIdDto?>> GetBook(int id)
    {

        return await _service.GetBook(id);
    }
    
    [HttpPost]
    public async Task<ApiResponse<bool>> AddBook(CreateBookDto bookDto)
    {
        return await _service.AddBook(bookDto);
    }
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateBook(int id, UpdateBookDto bookDto)
    {
        return await _service.UpdateBook(id, bookDto);
    }
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> DeleteBook(int id)
    {
        return await _service.DeleteBook(id);
    }
}
