using System.Net;
using System.Net.Http.Json;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Application.Abstractions;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests;

/// <summary>Runs the real app against a throwaway LocalDB database.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string db = $"PortfolioTests_{Guid.NewGuid():N}";
    public CapturingEmailService Emails { get; } = new();

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:PortfolioDb", $"Server=(localdb)\\MSSQLLocalDB;Database={db};Trusted_Connection=True;TrustServerCertificate=True");
        builder.UseSetting("RateLimit:LoginPerMinute", "1000");
        builder.UseSetting("RateLimit:FormsPerMinute", "1000");
        builder.ConfigureTestServices(s => s.AddSingleton<IEmailService>(Emails));
        builder.UseSetting("Uploads:Path", Path.Combine(Path.GetTempPath(), db));
    }

    public HttpClient NewClient() => CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    public Task InitializeAsync() => Task.CompletedTask;

    async Task IAsyncLifetime.DisposeAsync()
    {
        using (var scope = Services.CreateScope())
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureDeletedAsync();
        await base.DisposeAsync();
    }
}

/// <summary>Keeps sent emails in memory so tests can follow the links inside them.</summary>
public sealed class CapturingEmailService : IEmailService
{
    public System.Collections.Concurrent.ConcurrentQueue<(string To, string Subject, string Body)> Sent { get; } = new();

    public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        Sent.Enqueue((to, subject, body));
        return Task.CompletedTask;
    }

    public List<(string To, string Subject, string Body)> To(string to) => [.. Sent.Where(m => m.To == to)];

    /// <summary>Token from the last link sent to this address whose path contains the given fragment.</summary>
    public string Token(string to, string pathFragment) =>
        To(to).Select(m => System.Text.RegularExpressions.Regex.Match(m.Body, pathFragment + @"\?token=([^\s]+)"))
            .Last(m => m.Success).Groups[1].Value;
}

public class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Email = "omarosos912@gmail.com";

    [Theory]
    [InlineData("GET", "/api/admin/projects")]
    [InlineData("PUT", "/api/admin/profile")]
    [InlineData("POST", "/api/admin/uploads")]
    [InlineData("PUT", "/api/admin/account")]
    [InlineData("GET", "/api/auth/me")]
    public async Task Admin_endpoints_reject_anonymous(string method, string url)
    {
        var req = new HttpRequestMessage(new HttpMethod(method), url);
        if (url.EndsWith("uploads")) req.Content = new MultipartFormDataContent { { new ByteArrayContent([1]), "file", "a.png" } };
        var res = await factory.NewClient().SendAsync(req);
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Public_content_is_seeded()
    {
        var res = await factory.NewClient().GetAsync("/api/content");
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadAsStringAsync();
        Assert.Contains("sample-api", body);
    }

    [Fact]
    public async Task Wrong_password_is_rejected()
    {
        var res = await factory.NewClient().PostAsJsonAsync("/api/auth/login", new { email = Email, password = "nope" });
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Change_password_flow()
    {
        var client = factory.NewClient();
        (await client.PostAsJsonAsync("/api/auth/login", new { email = Email, password = "admin@123" })).EnsureSuccessStatusCode();
        (await client.GetAsync("/api/admin/projects")).EnsureSuccessStatusCode();

        var wrong = await client.PutAsJsonAsync("/api/admin/account", new { currentPassword = "bad", newPassword = "newpass123" });
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);

        (await client.PutAsJsonAsync("/api/admin/account", new { currentPassword = "admin@123", newPassword = "newpass123" })).EnsureSuccessStatusCode();

        var fresh = factory.NewClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await fresh.PostAsJsonAsync("/api/auth/login", new { email = Email, password = "admin@123" })).StatusCode);
        (await fresh.PostAsJsonAsync("/api/auth/login", new { email = Email, password = "newpass123" })).EnsureSuccessStatusCode();

        // restore for other tests in this fixture
        (await fresh.PutAsJsonAsync("/api/admin/account", new { currentPassword = "newpass123", newPassword = "admin@123" })).EnsureSuccessStatusCode();
    }
}
