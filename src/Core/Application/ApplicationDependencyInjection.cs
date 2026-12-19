using Application.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssembly(AssemblyRefrence.Assembly);
        services.AddScoped<ContentService>();
        services.AddScoped<ProfileService>();
        services.AddScoped<ProjectService>();
        services.AddScoped<TestimonialService>();
        services.AddScoped<StepService>();
        services.AddScoped<AuthService>();
        services.AddScoped<UserAuthService>();
        services.AddScoped<NewsletterService>();
        services.AddScoped<BlogService>();
        services.AddScoped<CommentService>();
        services.AddScoped<ReactionService>();
        return services;
    }
}
