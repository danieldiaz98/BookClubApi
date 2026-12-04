namespace BookClub.Domain.Entities;

public class DiscussionComment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClubId { get; set; }
    public Club Club { get; set; } = null!;

    public string AuthorName { get; set; } = string.Empty;
    public string ChapterTag { get; set; } = string.Empty; // Ej: "Cap. 1-5" o "Pág. 1-100"
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}