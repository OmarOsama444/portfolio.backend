using Application.Abstractions;
using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Services;

public class CommentService(
    IGenericRepository<Comment, Guid> comments,
    IGenericRepository<BlogPost, Guid> posts,
    IUnitOfWork unitOfWork,
    IBlogQueries queries)
{
    public async Task<List<CommentResponse>> List(string slug, Guid? userId, CancellationToken ct) =>
        await queries.Comments((await PublishedPost(slug, ct)).Id, userId, ct);

    public async Task<CommentResponse> Create(string slug, User user, CommentRequest r, CancellationToken ct)
    {
        if (!user.EmailConfirmed) throw new ForbiddenException("EMAIL_NOT_CONFIRMED");
        var post = await PublishedPost(slug, ct);
        Guid? parentId = null;
        if (r.ParentId is { } pid)
        {
            var parent = await comments.GetById(pid);
            if (parent is null || parent.PostId != post.Id) throw new NotFoundException("COMMENT_NOT_FOUND", pid);
            parentId = parent.ParentId ?? parent.Id; // replying to a reply stays in the same thread
        }
        var c = new Comment
        {
            Id = Guid.NewGuid(), PostId = post.Id, UserId = user.Id, ParentId = parentId, Body = r.Body.Trim(),
            CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow,
        };
        comments.Add(c);
        await unitOfWork.SaveChangesAsync(ct);
        return new CommentResponse(c.Id, c.ParentId, c.Body, c.CreatedAtUtc, false,
            new CommentAuthor(user.Id, user.DisplayName, user.AvatarUrl), new ReactionSummary([], null), true, []);
    }

    public async Task Update(Guid id, Guid userId, CommentUpdateRequest r, CancellationToken ct)
    {
        var c = await Get(id);
        if (c.UserId != userId) throw new ForbiddenException("NOT_YOUR_COMMENT");
        c.Body = r.Body.Trim();
        c.UpdatedAtUtc = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    /// <summary>Deletes a comment and its replies. Pass null userId for admin moderation.</summary>
    public async Task Delete(Guid id, Guid? userId, CancellationToken ct)
    {
        var c = await Get(id);
        if (userId is not null && c.UserId != userId) throw new ForbiddenException("NOT_YOUR_COMMENT");
        foreach (var reply in await comments.List(x => x.ParentId == id, ct)) comments.Remove(reply);
        comments.Remove(c);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public Task<List<AdminCommentResponse>> Recent(CancellationToken ct) => queries.RecentComments(100, ct);

    private async Task<Comment> Get(Guid id) => await comments.GetById(id) ?? throw new NotFoundException("COMMENT_NOT_FOUND", id);

    private async Task<BlogPost> PublishedPost(string slug, CancellationToken ct) =>
        await posts.FirstOrDefault(p => p.Slug == slug && p.Published, ct) ?? throw new NotFoundException("POST_NOT_FOUND", slug);
}
