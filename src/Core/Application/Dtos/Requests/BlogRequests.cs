using Domain.Entities;

namespace Application.Dtos.Requests;

public record BlogPostRequest(string Slug, string Title, string Subtitle, string? CoverImage, string Content, List<string> Tags, bool Published);

public record CommentRequest(string Body, Guid? ParentId);

public record CommentUpdateRequest(string Body);

public record ReactionRequest(ReactionType Type);

public record RegisterRequest(string Email, string Password, string DisplayName);

public record TokenRequest(string Token);

public record EmailRequest(string Email);

public record ResetPasswordRequest(string Token, string NewPassword);

public record UpdateMeRequest(string DisplayName);

public record ChangePasswordRequest(string? CurrentPassword, string NewPassword);

public record NewsletterToggleRequest(bool Subscribed);
