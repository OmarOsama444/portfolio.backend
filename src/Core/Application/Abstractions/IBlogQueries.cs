using Application.Dtos.Responses;

namespace Application.Abstractions;

/// <summary>Read-side queries for the blog (projections with counts), implemented with EF in Infrastructure.</summary>
public interface IBlogQueries
{
    Task<PostListResponse> ListPublished(string? tag, int page, int pageSize, CancellationToken ct);
    Task<List<TagResponse>> Tags(CancellationToken ct);
    Task<PostResponse?> GetPublished(string slug, Guid? userId, CancellationToken ct);
    Task<List<CommentResponse>> Comments(Guid postId, Guid? userId, CancellationToken ct);
    Task<List<AdminCommentResponse>> RecentComments(int take, CancellationToken ct);
}
