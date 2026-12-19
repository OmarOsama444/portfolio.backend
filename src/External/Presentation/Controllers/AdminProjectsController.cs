using Application.Dtos.Requests;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/admin/projects")]
public class AdminProjectsController(ProjectService service) : ControllerBase
{
    [HttpGet]
    public Task<List<Project>> List(CancellationToken ct) => service.List(ct);

    [HttpGet("{id:guid}")]
    public Task<Project> Get(Guid id) => service.Get(id);

    [HttpPost]
    public Task<Project> Create(ProjectRequest request, CancellationToken ct) => service.Create(request, ct);

    [HttpPut("{id:guid}")]
    public Task<Project> Update(Guid id, ProjectRequest request, CancellationToken ct) => service.Update(id, request, ct);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await service.Delete(id, ct);
        return NoContent();
    }
}
