using Application.Abstractions;
using Application.Dtos.Responses;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Services;

public class ReactionService(
    IGenericRepository<PostReaction, Guid> postReactions,
    IGenericRepository<CommentReaction, Guid> commentReactions,
    IGenericRepository<BlogPost, Guid> posts,
    IGenericRepository<Comment, Guid> comments,
    IUnitOfWork unitOfWork)
{
    /// <summary>Sets (or replaces) the user's reaction; null removes it.</summary>
    public async Task<ReactionSummary> ReactToPost(string slug, User user, ReactionType? type, CancellationToken ct)
    {
        var post = await posts.FirstOrDefault(p => p.Slug == slug && p.Published, ct) ?? throw new NotFoundException("POST_NOT_FOUND", slug);
        var existing = await postReactions.FirstOrDefault(r => r.PostId == post.Id && r.UserId == user.Id, ct);
        if (type is { } t)
        {
            EnsureConfirmed(user);
            if (existing is null) postReactions.Add(new PostReaction { PostId = post.Id, UserId = user.Id, Type = t, CreatedAtUtc = DateTime.UtcNow });
            else existing.Type = t;
        }
        else if (existing is not null)
        {
            postReactions.Remove(existing);
        }
        await unitOfWork.SaveChangesAsync(ct);
        var all = await postReactions.List(r => r.PostId == post.Id, ct);
        return Summarize(all.Select(r => (r.Type, r.UserId)), user.Id);
    }

    public async Task<ReactionSummary> ReactToComment(Guid commentId, User user, ReactionType? type, CancellationToken ct)
    {
        _ = await comments.GetById(commentId) ?? throw new NotFoundException("COMMENT_NOT_FOUND", commentId);
        var existing = await commentReactions.FirstOrDefault(r => r.CommentId == commentId && r.UserId == user.Id, ct);
        if (type is { } t)
        {
            EnsureConfirmed(user);
            if (existing is null) commentReactions.Add(new CommentReaction { CommentId = commentId, UserId = user.Id, Type = t, CreatedAtUtc = DateTime.UtcNow });
            else existing.Type = t;
        }
        else if (existing is not null)
        {
            commentReactions.Remove(existing);
        }
        await unitOfWork.SaveChangesAsync(ct);
        var all = await commentReactions.List(r => r.CommentId == commentId, ct);
        return Summarize(all.Select(r => (r.Type, r.UserId)), user.Id);
    }

    public static ReactionSummary Summarize(IEnumerable<(ReactionType Type, Guid UserId)> reactions, Guid? userId)
    {
        var list = reactions.ToList();
        return new ReactionSummary(
            list.GroupBy(r => r.Type).ToDictionary(g => g.Key, g => g.Count()),
            userId is null ? null : list.Where(r => r.UserId == userId).Select(r => (ReactionType?)r.Type).FirstOrDefault());
    }

    private static void EnsureConfirmed(User user)
    {
        if (!user.EmailConfirmed) throw new ForbiddenException("EMAIL_NOT_CONFIRMED");
    }
}
