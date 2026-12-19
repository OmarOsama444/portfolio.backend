using Application.Dtos.Requests;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/admin/testimonials")]
public class AdminTestimonialsController(TestimonialService service) : ControllerBase
{
    [HttpGet]
    public Task<List<Testimonial>> List(CancellationToken ct) => service.List(ct);

    [HttpGet("{id:guid}")]
    public Task<Testimonial> Get(Guid id) => service.Get(id);

    [HttpPost]
    public Task<Testimonial> Create(TestimonialRequest request, CancellationToken ct) => service.Create(request, ct);

    [HttpPut("{id:guid}")]
    public Task<Testimonial> Update(Guid id, TestimonialRequest request, CancellationToken ct) => service.Update(id, request, ct);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await service.Delete(id, ct);
        return NoContent();
    }
}
