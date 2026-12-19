using Application.Abstractions;
using Application.Dtos.Requests;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Services;

public class TestimonialService(IGenericRepository<Testimonial, Guid> testimonials, IUnitOfWork unitOfWork)
{
    public async Task<List<Testimonial>> List(CancellationToken ct) =>
        [.. (await testimonials.List(null, ct)).OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAtUtc)];

    public async Task<Testimonial> Get(Guid id) =>
        await testimonials.GetById(id) ?? throw new NotFoundException("TESTIMONIAL_NOT_FOUND", id);

    public async Task<Testimonial> Create(TestimonialRequest r, CancellationToken ct)
    {
        var t = new Testimonial { Id = Guid.NewGuid(), CreatedAtUtc = DateTime.UtcNow };
        Apply(t, r);
        testimonials.Add(t);
        await unitOfWork.SaveChangesAsync(ct);
        return t;
    }

    public async Task<Testimonial> Update(Guid id, TestimonialRequest r, CancellationToken ct)
    {
        var t = await Get(id);
        Apply(t, r);
        await unitOfWork.SaveChangesAsync(ct);
        return t;
    }

    public async Task Delete(Guid id, CancellationToken ct)
    {
        testimonials.Remove(await Get(id));
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static void Apply(Testimonial t, TestimonialRequest r)
    {
        t.Quote = r.Quote;
        t.Name = r.Name;
        t.When = r.When;
        t.SortOrder = r.SortOrder;
        t.UpdatedAtUtc = DateTime.UtcNow;
    }
}
