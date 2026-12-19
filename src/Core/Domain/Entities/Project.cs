using Domain.Abstractions;

namespace Domain.Entities;

public class Project : Entity
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = [];
    public string Summary { get; set; } = string.Empty;
    public List<string> Body { get; set; } = [];
    public string? Image { get; set; }
    public string? Link { get; set; }
    public bool Featured { get; set; }
    public int SortOrder { get; set; }
}
