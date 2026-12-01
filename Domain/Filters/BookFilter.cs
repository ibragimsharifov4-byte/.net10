namespace Domain.Filters;

public class BookFilter
{
    public string? Title { get; set; }
    public int? CreateYear { get; set; }
    public decimal? Price { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
