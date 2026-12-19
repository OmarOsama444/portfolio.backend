using Domain.Abstractions;

namespace Domain.Entities;

public class Testimonial : Entity
{
    public Guid Id { get; set; }
    public string Quote { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string When { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
