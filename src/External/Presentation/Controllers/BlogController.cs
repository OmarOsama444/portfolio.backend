using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Presentation.Extensions;

namespace Presentation.Controllers;

[ApiController]
[Route("api/blog")]
public class BlogController(BlogService blog, CommentService comments, ReactionService reactions, UserAuthService users) : ControllerBase
{
    [HttpGet("posts")]
    public Task<PostListResponse> List(string? tag, int page = 1, CancellationToken ct = default) => blog.List(tag, page, ct);

    [HttpGet("tags")]
    public Task<List<TagResponse>> Tags(CancellationToken ct) => blog.Tags(ct);

    [HttpGet("posts/{slug}")]
    public async Task<PostResponse> Get(string slug, CancellationToken ct) =>
        await blog.GetPublished(slug, await HttpContext.OptionalReaderId(), ct);

    [HttpGet("posts/{slug}/comments")]
    public async Task<List<CommentResponse>> Comments(string slug, CancellationToken ct) =>
        await comments.List(slug, await HttpContext.OptionalReaderId(), ct);

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpPost("posts/{slug}/comments")]
    [EnableRateLimiting(AuthSchemes.FormsRateLimitPolicy)]
    public async Task<CommentResponse> AddComment(string slug, CommentRequest request, CancellationToken ct) =>
        await comments.Create(slug, await users.Get(User.GetUserId()), request, ct);

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpPut("comments/{id:guid}")]
    public async Task<IActionResult> EditComment(Guid id, CommentUpdateRequest request, CancellationToken ct)
    {
        await comments.Update(id, User.GetUserId(), request, ct);
        return NoContent();
    }

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpDelete("comments/{id:guid}")]
    public async Task<IActionResult> DeleteComment(Guid id, CancellationToken ct)
    {
        await comments.Delete(id, User.GetUserId(), ct);
        return NoContent();
    }

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpPut("posts/{slug}/reaction")]
    public async Task<ReactionSummary> ReactToPost(string slug, ReactionRequest request, CancellationToken ct) =>
        await reactions.ReactToPost(slug, await users.Get(User.GetUserId()), request.Type, ct);

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpDelete("posts/{slug}/reaction")]
    public async Task<ReactionSummary> RemovePostReaction(string slug, CancellationToken ct) =>
        await reactions.ReactToPost(slug, await users.Get(User.GetUserId()), null, ct);

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpPut("comments/{id:guid}/reaction")]
    public async Task<ReactionSummary> ReactToComment(Guid id, ReactionRequest request, CancellationToken ct) =>
        await reactions.ReactToComment(id, await users.Get(User.GetUserId()), request.Type, ct);

    [Authorize(Policy = AuthSchemes.UserPolicy)]
    [HttpDelete("comments/{id:guid}/reaction")]
    public async Task<ReactionSummary> RemoveCommentReaction(Guid id, CancellationToken ct) =>
        await reactions.ReactToComment(id, await users.Get(User.GetUserId()), null, ct);
}
