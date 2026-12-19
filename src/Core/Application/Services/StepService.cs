using Application.Abstractions;
using Application.Dtos.Requests;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Services;

public class StepService(IGenericRepository<Step, Guid> steps, IUnitOfWork unitOfWork)
{
    public async Task<List<Step>> List(CancellationToken ct) =>
        [.. (await steps.List(null, ct)).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAtUtc)];

    public async Task<Step> Get(Guid id) =>
        await steps.GetById(id) ?? throw new NotFoundException("STEP_NOT_FOUND", id);

    public async Task<Step> Create(StepRequest r, CancellationToken ct)
    {
        var s = new Step { Id = Guid.NewGuid(), CreatedAtUtc = DateTime.UtcNow };
        Apply(s, r);
        steps.Add(s);
        await unitOfWork.SaveChangesAsync(ct);
        return s;
    }

    public async Task<Step> Update(Guid id, StepRequest r, CancellationToken ct)
    {
        var s = await Get(id);
        Apply(s, r);
        await unitOfWork.SaveChangesAsync(ct);
        return s;
    }

    public async Task Delete(Guid id, CancellationToken ct)
    {
        steps.Remove(await Get(id));
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static void Apply(Step s, StepRequest r)
    {
        s.Lead = r.Lead;
        s.Text = r.Text;
        s.SortOrder = r.SortOrder;
        s.UpdatedAtUtc = DateTime.UtcNow;
    }
}
