using Domain.Abstractions;

namespace Domain.Entities;

public class BlogPost : Entity
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string? CoverImage { get; set; }
    public string Content { get; set; } = string.Empty;        // markdown
    public List<string> Tags { get; set; } = [];
    public bool Published { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
    public int ReadingMinutes { get; set; }
    /// <summary>Set once the newsletter went out, so re-publishing never emails subscribers twice.</summary>
    public DateTime? NewsletterSentAtUtc { get; set; }

    public static int EstimateReadingMinutes(string markdown) =>
        Math.Max(1, (int)Math.Ceiling(markdown.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length / 230.0));
}
