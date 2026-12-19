using Application.Abstractions;
using Application.Dtos.Responses;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Services;

public class ContentService(
    IGenericRepository<Profile, int> profiles,
    IGenericRepository<Step, Guid> steps,
    IGenericRepository<Testimonial, Guid> testimonials,
    IGenericRepository<Project, Guid> projects)
{
    public async Task<SiteContentResponse> Get(CancellationToken ct)
    {
        var profile = await profiles.GetById(Profile.SingletonId) ?? throw new NotFoundException("PROFILE_NOT_FOUND");
        return new SiteContentResponse(
            profile,
            [.. (await steps.List(null, ct)).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAtUtc)],
            [.. (await testimonials.List(null, ct)).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAtUtc)],
            [.. (await projects.List(null, ct)).OrderBy(x => x.SortOrder).ThenByDescending(x => x.CreatedAtUtc)]);
    }
}
