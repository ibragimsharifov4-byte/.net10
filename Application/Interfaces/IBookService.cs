using Application.Responses;
using Domain.Filters;
using Application.DTOs.BookDtos;

namespace Application.Interfaces;

public interface IBookService
{
    Task<PageResponse<List<BookDto>>> GetBooks(BookFilter filter);
    Task<ApiResponse<bool>> AddBook(CreateBookDto bookDto);
    Task<ApiResponse<bool>> DeleteBook(int id);
    Task<ApiResponse<bool>> UpdateBook(int id, UpdateBookDto bookDto);
    Task<ApiResponse<BookByIdDto?>> GetBook(int id);
}
