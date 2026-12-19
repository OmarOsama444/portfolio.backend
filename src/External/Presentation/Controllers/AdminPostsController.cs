using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/admin/posts")]
public class AdminPostsController(BlogService blog) : ControllerBase
{
    [HttpGet]
    public Task<List<BlogPost>> List(CancellationToken ct) => blog.AdminList(ct);

    [HttpGet("{id:guid}")]
    public Task<BlogPost> Get(Guid id) => blog.Get(id);

    [HttpGet("tags")]
    public Task<List<TagResponse>> Tags(CancellationToken ct) => blog.Tags(ct);

    [HttpPost]
    public Task<BlogPost> Create(BlogPostRequest request, CancellationToken ct) => blog.Create(request, ct);

    [HttpPut("{id:guid}")]
    public Task<BlogPost> Update(Guid id, BlogPostRequest request, CancellationToken ct) => blog.Update(id, request, ct);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await blog.Delete(id, ct);
        return NoContent();
    }
}

[ApiController]
[Authorize]
[Route("api/admin/comments")]
public class AdminCommentsController(CommentService comments) : ControllerBase
{
    [HttpGet]
    public Task<List<AdminCommentResponse>> Recent(CancellationToken ct) => comments.Recent(ct);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await comments.Delete(id, null, ct);
        return NoContent();
    }
}
