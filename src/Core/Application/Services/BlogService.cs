using Application.Abstractions;
using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Services;

public class BlogService(
    IGenericRepository<BlogPost, Guid> posts,
    IUnitOfWork unitOfWork,
    IFileService files,
    IBlogQueries queries,
    NewsletterService newsletter)
{
    public const int PageSize = 10;

    public Task<PostListResponse> List(string? tag, int page, CancellationToken ct) =>
        queries.ListPublished(string.IsNullOrWhiteSpace(tag) ? null : NormalizeTag(tag), Math.Max(1, page), PageSize, ct);

    public Task<List<TagResponse>> Tags(CancellationToken ct) => queries.Tags(ct);

    public async Task<PostResponse> GetPublished(string slug, Guid? userId, CancellationToken ct) =>
        await queries.GetPublished(slug, userId, ct) ?? throw new NotFoundException("POST_NOT_FOUND", slug);

    // ---- admin ----

    public async Task<List<BlogPost>> AdminList(CancellationToken ct) =>
        [.. (await posts.List(null, ct)).OrderByDescending(p => p.UpdatedAtUtc)];

    public async Task<BlogPost> Get(Guid id) => await posts.GetById(id) ?? throw new NotFoundException("POST_NOT_FOUND", id);

    public async Task<BlogPost> Create(BlogPostRequest r, CancellationToken ct)
    {
        await EnsureSlugFree(r.Slug, null, ct);
        var post = new BlogPost { Id = Guid.NewGuid(), CreatedAtUtc = DateTime.UtcNow };
        Apply(post, r);
        posts.Add(post);
        await unitOfWork.SaveChangesAsync(ct);
        await SendNewsletterIfFirstPublish(post, ct);
        return post;
    }

    public async Task<BlogPost> Update(Guid id, BlogPostRequest r, CancellationToken ct)
    {
        var post = await Get(id);
        await EnsureSlugFree(r.Slug, id, ct);
        var oldCover = post.CoverImage;
        Apply(post, r);
        await unitOfWork.SaveChangesAsync(ct);
        if (oldCover != post.CoverImage) await files.RemoveFileAsync(oldCover);
        await SendNewsletterIfFirstPublish(post, ct);
        return post;
    }

    public async Task Delete(Guid id, CancellationToken ct)
    {
        var post = await Get(id);
        posts.Remove(post); // comments and reactions are removed by the database (cascade)
        await unitOfWork.SaveChangesAsync(ct);
        await files.RemoveFileAsync(post.CoverImage);
    }

    private async Task SendNewsletterIfFirstPublish(BlogPost post, CancellationToken ct)
    {
        if (!post.Published || post.NewsletterSentAtUtc is not null) return;
        await newsletter.NotifyNewPost(post, ct);
        post.NewsletterSentAtUtc = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task EnsureSlugFree(string slug, Guid? exceptId, CancellationToken ct)
    {
        if (await posts.Any(p => p.Slug == slug && p.Id != exceptId, ct)) throw new ConflictException("POST_SLUG_TAKEN", slug);
    }

    private static void Apply(BlogPost p, BlogPostRequest r)
    {
        p.Slug = r.Slug;
        p.Title = r.Title.Trim();
        p.Subtitle = r.Subtitle.Trim();
        p.CoverImage = string.IsNullOrWhiteSpace(r.CoverImage) ? null : r.CoverImage;
        p.Content = r.Content;
        p.Tags = [.. r.Tags.Select(NormalizeTag).Where(t => t.Length > 0).Distinct()];
        p.ReadingMinutes = BlogPost.EstimateReadingMinutes(r.Content);
        p.Published = r.Published;
        if (r.Published) p.PublishedAtUtc ??= DateTime.UtcNow; // keep the original date when re-published
        p.UpdatedAtUtc = DateTime.UtcNow;
    }

    /// <summary>"  Web   Dev " -> "web dev"</summary>
    public static string NormalizeTag(string tag) =>
        string.Join(' ', tag.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
