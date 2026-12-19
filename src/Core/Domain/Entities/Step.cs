using Domain.Abstractions;

namespace Domain.Entities;

public class Step : Entity
{
    public Guid Id { get; set; }
    public string Lead { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
