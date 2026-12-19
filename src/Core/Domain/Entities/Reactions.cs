namespace Domain.Entities;

public enum ReactionType
{
    Clap,
    Love,
    Insightful,
    Funny,
    Fire,
}

/// <summary>One reaction per user per post.</summary>
public class PostReaction
{
    public Guid PostId { get; set; }
    public Guid UserId { get; set; }
    public ReactionType Type { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

/// <summary>One reaction per user per comment.</summary>
public class CommentReaction
{
    public Guid CommentId { get; set; }
    public Guid UserId { get; set; }
    public ReactionType Type { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
