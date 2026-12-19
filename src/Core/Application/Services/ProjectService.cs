using Application.Abstractions;
using Application.Dtos.Requests;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Services;

public class ProjectService(IGenericRepository<Project, Guid> projects, IUnitOfWork unitOfWork, IFileService files)
{
    public async Task<List<Project>> List(CancellationToken ct) =>
        [.. (await projects.List(null, ct)).OrderBy(x => x.SortOrder).ThenByDescending(x => x.CreatedAtUtc)];

    public async Task<Project> Get(Guid id) =>
        await projects.GetById(id) ?? throw new NotFoundException("PROJECT_NOT_FOUND", id);

    public async Task<Project> Create(ProjectRequest r, CancellationToken ct)
    {
        await EnsureSlugFree(r.Slug, null, ct);
        var p = new Project { Id = Guid.NewGuid(), CreatedAtUtc = DateTime.UtcNow };
        Apply(p, r);
        projects.Add(p);
        await unitOfWork.SaveChangesAsync(ct);
        return p;
    }

    public async Task<Project> Update(Guid id, ProjectRequest r, CancellationToken ct)
    {
        var p = await Get(id);
        await EnsureSlugFree(r.Slug, id, ct);
        var oldImage = p.Image;
        Apply(p, r);
        await unitOfWork.SaveChangesAsync(ct);
        if (oldImage != p.Image) await files.RemoveFileAsync(oldImage);
        return p;
    }

    public async Task Delete(Guid id, CancellationToken ct)
    {
        var p = await Get(id);
        projects.Remove(p);
        await unitOfWork.SaveChangesAsync(ct);
        await files.RemoveFileAsync(p.Image);
    }

    private async Task EnsureSlugFree(string slug, Guid? exceptId, CancellationToken ct)
    {
        if (await projects.Any(x => x.Slug == slug && x.Id != exceptId, ct))
            throw new ConflictException("PROJECT_SLUG_TAKEN", slug);
    }

    private static void Apply(Project p, ProjectRequest r)
    {
        p.Slug = r.Slug;
        p.Title = r.Title;
        p.Client = r.Client;
        p.Year = r.Year;
        p.Tags = r.Tags;
        p.Summary = r.Summary;
        p.Body = r.Body;
        p.Image = string.IsNullOrWhiteSpace(r.Image) ? null : r.Image;
        p.Link = string.IsNullOrWhiteSpace(r.Link) ? null : r.Link;
        p.Featured = r.Featured;
        p.SortOrder = r.SortOrder;
        p.UpdatedAtUtc = DateTime.UtcNow;
    }
}
