using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IAuthorRepository
{
    Task<bool> AddAuthor(Author author);
    Task<bool> DeleteAuthor(int id);
    Task<(List<Author> Items, int TotalRecords)> GetAuthors(AuthorFilter filter);
    Task<Author> GetAuthor(int id);
    Task<bool> UpdateAuthor(Author author);
}