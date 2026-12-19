namespace Application.Options;

public class AppOptions
{
    /// <summary>Public site URL used to build links in emails, e.g. https://example.com (no trailing slash).</summary>
    public string PublicUrl { get; set; } = "http://localhost:5120";
}
