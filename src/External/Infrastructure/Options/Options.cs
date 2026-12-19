namespace Infrastructure.Options;

public class MigrationOptions
{
    public bool DatabaseOnStartup { get; set; }
}

public class UploadOptions
{
    /// <summary>Folder for uploaded files, relative to the content root (kept outside wwwroot).</summary>
    public string Path { get; set; } = "uploads";
    public long MaxBytes { get; set; } = 5 * 1024 * 1024;
}

public class AdminSeedOptions
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
