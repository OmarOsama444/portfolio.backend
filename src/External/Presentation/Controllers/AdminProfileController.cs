using Application.Dtos.Requests;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/admin/profile")]
public class AdminProfileController(ProfileService profiles) : ControllerBase
{
    [HttpPut]
    public Task<Profile> Update(ProfileRequest request, CancellationToken ct) => profiles.Update(request, ct);
}
