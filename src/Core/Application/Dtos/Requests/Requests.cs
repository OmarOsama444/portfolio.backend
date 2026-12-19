using Domain.Entities;

namespace Application.Dtos.Requests;

public record LoginRequest(string Email, string Password);

public record ChangeAccountRequest(string CurrentPassword, string? NewEmail, string? NewPassword);

public record ProfileRequest(
    string Name, string Role, string Headline, string Intro, bool Available, string Email,
    List<string> About, List<Stat> Stats, List<Social> Socials);

public record ProjectRequest(
    string Slug, string Title, string Client, string Year, List<string> Tags, string Summary,
    List<string> Body, string? Image, string? Link, bool Featured, int SortOrder);

public record TestimonialRequest(string Quote, string Name, string When, int SortOrder);

public record StepRequest(string Lead, string Text, int SortOrder);
