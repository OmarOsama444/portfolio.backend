using Application.Abstractions;
using Application.Dtos.Responses;
using Application.Services;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Queries;

public class BlogQueries(AppDbContext db) : IBlogQueries
{
    public async Task<PostListResponse> ListPublished(string? tag, int page, int pageSize, CancellationToken ct)
    {
        var q = db.BlogPosts.AsNoTracking().Where(p => p.Published);
        if (tag is not null) q = q.Where(p => p.Tags.Contains(tag));
        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(p => p.PublishedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PostSummaryResponse(
                p.Id, p.Slug, p.Title, p.Subtitle, p.CoverImage, p.Tags, p.PublishedAtUtc!.Value, p.ReadingMinutes,
                db.Comments.Count(c => c.PostId == p.Id),
                db.PostReactions.Count(r => r.PostId == p.Id)))
            .ToListAsync(ct);
        return new PostListResponse(items, total, page, pageSize);
    }

    public async Task<List<TagResponse>> Tags(CancellationToken ct)
    {
        // shortcut: counts tags in memory; fine for a personal blog, move to SQL (OPENJSON) if posts reach the thousands.
        var tagLists = await db.BlogPosts.AsNoTracking().Where(p => p.Published).Select(p => p.Tags).ToListAsync(ct);
        return [.. tagLists.SelectMany(t => t).GroupBy(t => t).Select(g => new TagResponse(g.Key, g.Count()))
            .OrderByDescending(t => t.Count).ThenBy(t => t.Tag)];
    }

    public async Task<PostResponse?> GetPublished(string slug, Guid? userId, CancellationToken ct)
    {
        var p = await db.BlogPosts.AsNoTracking().FirstOrDefaultAsync(x => x.Slug == slug && x.Published, ct);
        if (p is null) return null;
        var reactions = await db.PostReactions.AsNoTracking().Where(r => r.PostId == p.Id).Select(r => new { r.Type, r.UserId }).ToListAsync(ct);
        var commentCount = await db.Comments.CountAsync(c => c.PostId == p.Id, ct);
        var author = await db.Profiles.AsNoTracking().Select(x => x.Name).FirstOrDefaultAsync(ct) ?? "";
        return new PostResponse(
            p.Id, p.Slug, p.Title, p.Subtitle, p.CoverImage, p.Content, p.Tags, p.PublishedAtUtc!.Value, p.UpdatedAtUtc,
            p.ReadingMinutes, author, ReactionService.Summarize(reactions.Select(r => (r.Type, r.UserId)), userId), commentCount);
    }

    public async Task<List<CommentResponse>> Comments(Guid postId, Guid? userId, CancellationToken ct)
    {
        var rows = await db.Comments.AsNoTracking()
            .Where(c => c.PostId == postId)
            .OrderBy(c => c.CreatedAtUtc)
            .Select(c => new { c.Id, c.ParentId, c.Body, c.CreatedAtUtc, c.UpdatedAtUtc, c.UserId, c.User!.DisplayName, c.User.AvatarUrl })
            .ToListAsync(ct);
        var reactions = (await db.CommentReactions.AsNoTracking()
                .Where(r => db.Comments.Any(c => c.Id == r.CommentId && c.PostId == postId))
                .Select(r => new { r.CommentId, r.Type, r.UserId })
                .ToListAsync(ct))
            .ToLookup(r => r.CommentId);

        var byId = rows.ToDictionary(r => r.Id, r => new CommentResponse(
            r.Id, r.ParentId, r.Body, r.CreatedAtUtc, r.UpdatedAtUtc > r.CreatedAtUtc.AddSeconds(1),
            new CommentAuthor(r.UserId, r.DisplayName, r.AvatarUrl),
            ReactionService.Summarize(reactions[r.Id].Select(x => (x.Type, x.UserId)), userId),
            userId == r.UserId, []));

        var top = new List<CommentResponse>();
        foreach (var r in rows)
        {
            var c = byId[r.Id];
            if (r.ParentId is { } pid && byId.TryGetValue(pid, out var parent)) parent.Replies.Add(c);
            else if (r.ParentId is null) top.Add(c);
        }
        return top;
    }

    public Task<List<AdminCommentResponse>> RecentComments(int take, CancellationToken ct) =>
        db.Comments.AsNoTracking()
            .OrderByDescending(c => c.CreatedAtUtc)
            .Take(take)
            .Select(c => new AdminCommentResponse(c.Id, c.Post!.Slug, c.Post.Title, c.Body, c.User!.DisplayName, c.User.Email, c.CreatedAtUtc, c.ParentId != null))
            .ToListAsync(ct);
}
