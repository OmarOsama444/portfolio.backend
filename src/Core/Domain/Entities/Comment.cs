using Domain.Abstractions;

namespace Domain.Entities;

public class Comment : Entity
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public BlogPost? Post { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    /// <summary>Null for a top-level comment; otherwise the top-level comment this replies to (threads are one level deep).</summary>
    public Guid? ParentId { get; set; }
    public string Body { get; set; } = string.Empty;           // plain text
}
