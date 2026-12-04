namespace BookClub.Domain.Entities;

public class Club
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = String.Empty;
    public string? Description { get; set; } = String.Empty;
    public string InviteCode { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Guid? CurrentBookId { get; set; }
    public Book? CurrentBook { get; set; }

    public ICollection<ClubMember> Members { get; set; } = [];
    public ICollection<DiscussionComment> Comments { get; set; } = [];
}