namespace BookClub.Domain.Entities;

public class Book
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = String.Empty;
    public string Author { get; set; } = String.Empty;
    public string Genre { get; set; } = String.Empty;
    public int TotalPages { get; set; }
    public string? CoverUrl { get; set; }
    public int YearPublished { get; set; }
}