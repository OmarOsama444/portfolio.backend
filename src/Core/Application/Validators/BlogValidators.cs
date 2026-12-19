using Application.Dtos.Requests;
using FluentValidation;

namespace Application.Validators;

public class BlogPostRequestValidator : AbstractValidator<BlogPostRequest>
{
    public BlogPostRequestValidator()
    {
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(150).Matches("^[a-z0-9]+(-[a-z0-9]+)*$")
            .WithMessage("Slug must be lowercase letters, numbers and dashes.");
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Subtitle).MaximumLength(300);
        RuleFor(x => x.Content).NotNull().MaximumLength(200_000);
        RuleFor(x => x.CoverImage).MaximumLength(500).Must(Rules.IsImageUrl!).When(x => !string.IsNullOrEmpty(x.CoverImage))
            .WithMessage("Cover image must be an /uploads/ path or http(s) URL.");
        RuleFor(x => x.Tags).NotNull().Must(t => t.Count <= 8).WithMessage("Use at most 8 tags.");
        RuleForEach(x => x.Tags).NotEmpty().MaximumLength(30);
    }
}

public class CommentRequestValidator : AbstractValidator<CommentRequest>
{
    public CommentRequestValidator() => RuleFor(x => x.Body).NotEmpty().MaximumLength(2000);
}

public class CommentUpdateRequestValidator : AbstractValidator<CommentUpdateRequest>
{
    public CommentUpdateRequestValidator() => RuleFor(x => x.Body).NotEmpty().MaximumLength(2000);
}

public class ReactionRequestValidator : AbstractValidator<ReactionRequest>
{
    public ReactionRequestValidator() => RuleFor(x => x.Type).IsInEnum();
}

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(256);
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(60);
    }
}

public class TokenRequestValidator : AbstractValidator<TokenRequest>
{
    public TokenRequestValidator() => RuleFor(x => x.Token).NotEmpty().MaximumLength(2000);
}

public class EmailRequestValidator : AbstractValidator<EmailRequest>
{
    public EmailRequestValidator() => RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
}

public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordRequestValidator()
    {
        RuleFor(x => x.Token).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(256);
    }
}

public class UpdateMeRequestValidator : AbstractValidator<UpdateMeRequest>
{
    public UpdateMeRequestValidator() => RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(60);
}

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator() => RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(256);
}
