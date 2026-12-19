using Domain.Abstractions;

namespace Domain.Entities;

/// <summary>Single row (Id = 1) holding site-wide content.</summary>
public class Profile : Entity
{
    public const int SingletonId = 1;
    public int Id { get; set; } = SingletonId;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;
    public string Intro { get; set; } = string.Empty;
    public bool Available { get; set; }
    public string Email { get; set; } = string.Empty;
    public List<string> About { get; set; } = [];
    public List<Stat> Stats { get; set; } = [];
    public List<Social> Socials { get; set; } = [];
}

public class Stat
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public class Social
{
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
