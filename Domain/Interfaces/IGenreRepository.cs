using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IGenreRepository
{
    Task<bool> AddGenre(Genre genre);
    Task<bool> DeleteGenre(int id);
    Task<Genre> GetGenre(int id);
    Task<(List<Genre> Items, int TotalRecords)> GetGenres(GenreFilter filter);
    Task<bool> UpdateGenre(Genre genre);
}