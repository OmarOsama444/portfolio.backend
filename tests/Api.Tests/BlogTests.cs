using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests;

public class BlogTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<HttpClient> Admin()
    {
        var c = factory.NewClient();
        (await c.PostAsJsonAsync("/api/auth/login", new { email = "omarosos912@gmail.com", password = "admin@123" })).EnsureSuccessStatusCode();
        return c;
    }

    private async Task<(HttpClient Client, string Email)> Reader(bool confirm = true)
    {
        var email = $"r{Guid.NewGuid():N}@test.dev";
        var c = factory.NewClient();
        (await c.PostAsJsonAsync("/api/users/register", new { email, password = "password1", displayName = "Reader" })).EnsureSuccessStatusCode();
        if (confirm)
            (await c.PostAsJsonAsync("/api/users/confirm-email", new { token = factory.Emails.Token(email, "/confirm-email") })).EnsureSuccessStatusCode();
        return (c, email);
    }

    private static async Task<JsonElement> Json(HttpResponseMessage res)
    {
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static object Post(string slug, bool published, params string[] tags) =>
        new { slug, title = "Hello " + slug, subtitle = "Sub", coverImage = (string?)null, content = "# Hi\n\nSome **markdown** text.", tags, published };

    [Fact]
    public async Task Reader_cookie_cannot_reach_admin_endpoints()
    {
        var (reader, _) = await Reader();
        Assert.Equal(HttpStatusCode.Unauthorized, (await reader.GetAsync("/api/admin/posts")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await reader.PostAsJsonAsync("/api/admin/posts", Post("x", true))).StatusCode);
    }

    [Fact]
    public async Task Publishing_emails_confirmed_subscribers_once()
    {
        var anon = factory.NewClient();
        var confirmed = $"s{Guid.NewGuid():N}@test.dev";
        var pending = $"p{Guid.NewGuid():N}@test.dev";
        (await anon.PostAsJsonAsync("/api/newsletter/subscribe", new { email = confirmed })).EnsureSuccessStatusCode();
        (await anon.PostAsJsonAsync("/api/newsletter/subscribe", new { email = pending })).EnsureSuccessStatusCode();
        (await anon.PostAsJsonAsync("/api/newsletter/confirm", new { token = factory.Emails.Token(confirmed, "/newsletter/confirm") })).EnsureSuccessStatusCode();

        var admin = await Admin();
        var slug = $"news-{Guid.NewGuid():N}"[..20];
        var draft = await Json(await admin.PostAsJsonAsync("/api/admin/posts", Post(slug, false, "Dotnet")));
        Assert.DoesNotContain(factory.Emails.To(confirmed), m => m.Subject.StartsWith("New post"));
        Assert.Equal(HttpStatusCode.NotFound, (await anon.GetAsync($"/api/blog/posts/{slug}")).StatusCode); // drafts are hidden

        var id = draft.GetProperty("id").GetString();
        (await admin.PutAsJsonAsync($"/api/admin/posts/{id}", Post(slug, true, "Dotnet"))).EnsureSuccessStatusCode();
        (await admin.PutAsJsonAsync($"/api/admin/posts/{id}", Post(slug, true, "Dotnet"))).EnsureSuccessStatusCode();

        Assert.Single(factory.Emails.To(confirmed), m => m.Subject.StartsWith("New post"));
        Assert.DoesNotContain(factory.Emails.To(pending), m => m.Subject.StartsWith("New post"));

        var list = await Json(await anon.GetAsync("/api/blog/posts?tag=dotnet"));
        Assert.Contains(list.GetProperty("items").EnumerateArray(), p => p.GetProperty("slug").GetString() == slug);

        // unsubscribe link works
        var unsub = factory.Emails.Token(confirmed, "/newsletter/unsubscribe");
        (await anon.PostAsJsonAsync("/api/newsletter/unsubscribe", new { token = unsub })).EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Comments_replies_reactions_and_cascade_delete()
    {
        var admin = await Admin();
        var slug = $"talk-{Guid.NewGuid():N}"[..20];
        var post = await Json(await admin.PostAsJsonAsync("/api/admin/posts", Post(slug, true)));

        var (unverified, _) = await Reader(confirm: false);
        Assert.Equal(HttpStatusCode.Forbidden, (await unverified.PostAsJsonAsync($"/api/blog/posts/{slug}/comments", new { body = "hi" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.NewClient().PostAsJsonAsync($"/api/blog/posts/{slug}/comments", new { body = "hi" })).StatusCode);

        var (alice, _) = await Reader();
        var (bob, _) = await Reader();
        var top = await Json(await alice.PostAsJsonAsync($"/api/blog/posts/{slug}/comments", new { body = "Great post" }));
        var topId = top.GetProperty("id").GetString();
        var reply = await Json(await bob.PostAsJsonAsync($"/api/blog/posts/{slug}/comments", new { body = "Agreed", parentId = topId }));
        var replyToReply = await Json(await alice.PostAsJsonAsync($"/api/blog/posts/{slug}/comments", new { body = "Thanks", parentId = reply.GetProperty("id").GetString() }));
        Assert.Equal(topId, replyToReply.GetProperty("parentId").GetString()); // threads stay one level deep

        // bob may not edit or delete alice's comment
        Assert.Equal(HttpStatusCode.Forbidden, (await bob.PutAsJsonAsync($"/api/blog/comments/{topId}", new { body = "hacked" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await bob.DeleteAsync($"/api/blog/comments/{topId}")).StatusCode);

        // one reaction per user, replaceable and removable
        await Json(await alice.PutAsJsonAsync($"/api/blog/posts/{slug}/reaction", new { type = "Clap" }));
        await Json(await bob.PutAsJsonAsync($"/api/blog/posts/{slug}/reaction", new { type = "Clap" }));
        var swapped = await Json(await bob.PutAsJsonAsync($"/api/blog/posts/{slug}/reaction", new { type = "Fire" }));
        Assert.Equal(1, swapped.GetProperty("counts").GetProperty("Clap").GetInt32());
        Assert.Equal(1, swapped.GetProperty("counts").GetProperty("Fire").GetInt32());
        Assert.Equal("Fire", swapped.GetProperty("mine").GetString());
        var removed = await Json(await bob.DeleteAsync($"/api/blog/posts/{slug}/reaction"));
        Assert.False(removed.GetProperty("counts").TryGetProperty("Fire", out _));
        await Json(await bob.PutAsJsonAsync($"/api/blog/comments/{topId}/reaction", new { type = "Love" }));

        var thread = await Json(await alice.GetAsync($"/api/blog/posts/{slug}/comments"));
        var first = thread.EnumerateArray().Single();
        Assert.True(first.GetProperty("mine").GetBoolean());
        Assert.Equal(2, first.GetProperty("replies").GetArrayLength());
        Assert.Equal(1, first.GetProperty("reactions").GetProperty("counts").GetProperty("Love").GetInt32());

        // deleting the post removes its comments, replies and reactions
        var postId = post.GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/posts/{postId}")).StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(0, await db.Comments.CountAsync(c => c.PostId == postId));
        Assert.Equal(0, await db.PostReactions.CountAsync(r => r.PostId == postId));
    }

    [Fact]
    public async Task Reset_password_token_works_once()
    {
        var (_, email) = await Reader();
        var anon = factory.NewClient();
        (await anon.PostAsJsonAsync("/api/users/forgot-password", new { email })).EnsureSuccessStatusCode();
        (await anon.PostAsJsonAsync("/api/users/forgot-password", new { email = "nobody@test.dev" })).EnsureSuccessStatusCode(); // no account leak
        var token = factory.Emails.Token(email, "/reset-password");

        (await anon.PostAsJsonAsync("/api/users/reset-password", new { token, newPassword = "brandnew1" })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.BadRequest, (await anon.PostAsJsonAsync("/api/users/reset-password", new { token, newPassword = "again1234" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await anon.PostAsJsonAsync("/api/users/reset-password", new { token = "forged", newPassword = "again1234" })).StatusCode);

        (await factory.NewClient().PostAsJsonAsync("/api/users/login", new { email, password = "brandnew1" })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.NewClient().PostAsJsonAsync("/api/users/login", new { email, password = "password1" })).StatusCode);
    }

    [Fact]
    public async Task Me_is_null_when_signed_out()
    {
        var me = await Json(await factory.NewClient().GetAsync("/api/users/me"));
        Assert.Equal(JsonValueKind.Null, me.GetProperty("user").ValueKind);
    }
}
