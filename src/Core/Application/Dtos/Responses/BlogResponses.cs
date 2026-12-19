using Domain.Entities;

namespace Application.Dtos.Responses;

public record PostSummaryResponse(
    Guid Id, string Slug, string Title, string Subtitle, string? CoverImage, List<string> Tags,
    DateTime PublishedAtUtc, int ReadingMinutes, int CommentCount, int ReactionCount);

public record PostListResponse(List<PostSummaryResponse> Items, int Total, int Page, int PageSize);

public record PostResponse(
    Guid Id, string Slug, string Title, string Subtitle, string? CoverImage, string Content, List<string> Tags,
    DateTime PublishedAtUtc, DateTime UpdatedAtUtc, int ReadingMinutes, string AuthorName,
    ReactionSummary Reactions, int CommentCount);

public record ReactionSummary(Dictionary<ReactionType, int> Counts, ReactionType? Mine);

public record CommentAuthor(Guid Id, string DisplayName, string? AvatarUrl);

public record CommentResponse(
    Guid Id, Guid? ParentId, string Body, DateTime CreatedAtUtc, bool Edited, CommentAuthor Author,
    ReactionSummary Reactions, bool Mine, List<CommentResponse> Replies);

public record TagResponse(string Tag, int Count);

public record AdminCommentResponse(
    Guid Id, string PostSlug, string PostTitle, string Body, string AuthorName, string AuthorEmail, DateTime CreatedAtUtc, bool IsReply);

public record UserResponse(Guid Id, string Email, string DisplayName, bool EmailConfirmed, bool HasPassword, string? AvatarUrl, bool Subscribed);

/// <summary>User is null when nobody is signed in (avoids 401 noise on every page load).</summary>
public record MeResponse(UserResponse? User);
