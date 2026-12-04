namespace BookClub.Domain.Entities;

public class ClubMember
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClubId { get; set; }
    public Club Club { get; set; } = null!;

    public string UserName { get; set; } = string.Empty;
    public int CurrentPage { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}