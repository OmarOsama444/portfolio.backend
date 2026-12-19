using Application.Dtos.Requests;
using FluentValidation;

namespace Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(256);
    }
}

public class ChangeAccountRequestValidator : AbstractValidator<ChangeAccountRequest>
{
    public ChangeAccountRequestValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty();
        RuleFor(x => x.NewEmail).EmailAddress().MaximumLength(256).When(x => !string.IsNullOrWhiteSpace(x.NewEmail));
        RuleFor(x => x.NewPassword).MinimumLength(8).MaximumLength(256).When(x => !string.IsNullOrEmpty(x.NewPassword));
        RuleFor(x => x).Must(x => !string.IsNullOrWhiteSpace(x.NewEmail) || !string.IsNullOrEmpty(x.NewPassword))
            .WithMessage("Provide a new email or a new password.");
    }
}

public class ProfileRequestValidator : AbstractValidator<ProfileRequest>
{
    public ProfileRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Role).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Headline).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Intro).MaximumLength(2000);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.About).NotNull();
        RuleFor(x => x.Stats).NotNull();
        RuleForEach(x => x.Stats).ChildRules(s => { s.RuleFor(x => x.Value).NotEmpty(); s.RuleFor(x => x.Label).NotEmpty(); });
        RuleFor(x => x.Socials).NotNull();
        RuleForEach(x => x.Socials).ChildRules(s =>
        {
            s.RuleFor(x => x.Label).NotEmpty();
            s.RuleFor(x => x.Url).NotEmpty().Must(Rules.IsHttpUrl).WithMessage("Url must be http(s).");
        });
    }
}

public class ProjectRequestValidator : AbstractValidator<ProjectRequest>
{
    public ProjectRequestValidator()
    {
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(100).Matches("^[a-z0-9]+(-[a-z0-9]+)*$")
            .WithMessage("Slug must be lowercase letters, numbers and dashes.");
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Client).MaximumLength(200);
        RuleFor(x => x.Year).MaximumLength(20);
        RuleFor(x => x.Summary).MaximumLength(1000);
        RuleFor(x => x.Tags).NotNull();
        RuleFor(x => x.Body).NotNull();
        RuleFor(x => x.Image).MaximumLength(500).Must(Rules.IsImageUrl!).When(x => !string.IsNullOrEmpty(x.Image))
            .WithMessage("Image must be an /uploads/ path or http(s) URL.");
        RuleFor(x => x.Link).MaximumLength(500).Must(Rules.IsHttpUrl!).When(x => !string.IsNullOrEmpty(x.Link))
            .WithMessage("Link must be http(s).");
    }
}

public class TestimonialRequestValidator : AbstractValidator<TestimonialRequest>
{
    public TestimonialRequestValidator()
    {
        RuleFor(x => x.Quote).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.When).MaximumLength(100);
    }
}

public class StepRequestValidator : AbstractValidator<StepRequest>
{
    public StepRequestValidator()
    {
        RuleFor(x => x.Lead).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Text).MaximumLength(1000);
    }
}

internal static class Rules
{
    // Blocks javascript:/data: URLs from ending up in href/src attributes.
    public static bool IsHttpUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);

    public static bool IsImageUrl(string url) => url.StartsWith("/uploads/") || IsHttpUrl(url);
}
