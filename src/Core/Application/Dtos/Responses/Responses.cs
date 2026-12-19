using Domain.Entities;

namespace Application.Dtos.Responses;

public record SiteContentResponse(Profile Profile, List<Step> Steps, List<Testimonial> Testimonials, List<Project> Projects);

public record AdminResponse(Guid Id, string Email);

public record UploadResponse(string Url);
