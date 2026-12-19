using Application.Abstractions;
using Application.Services;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Api.Extensions;

public static class SeedExtension
{
    public static async Task SeedData(this IApplicationBuilder application)
    {
        using var scope = application.ApplicationServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;

        if (!await db.AdminUsers.AnyAsync())
        {
            var seed = scope.ServiceProvider.GetRequiredService<IOptions<AdminSeedOptions>>().Value;
            if (string.IsNullOrWhiteSpace(seed.Email) || string.IsNullOrWhiteSpace(seed.Password))
                throw new InvalidOperationException("AdminSeed:Email and AdminSeed:Password must be set to create the first admin.");
            var admin = new AdminUser { Id = Guid.NewGuid(), Email = AuthService.Normalize(seed.Email), CreatedAtUtc = now, UpdatedAtUtc = now };
            admin.PasswordHash = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>().Hash(admin, seed.Password);
            db.AdminUsers.Add(admin);
        }

        if (!await db.Profiles.AnyAsync())
        {
            db.Profiles.Add(new Profile
            {
                Name = "Omar Osama",
                Role = "Software Developer",
                Headline = "I build things that work, and look good doing it.",
                Intro = "Developer focused on clean, fast web apps. Below is a notebook of things I have built, shipped and learned from.",
                Available = true,
                Email = "you@example.com",
                About =
                [
                    "Write a short paragraph about who you are and what you care about.",
                    "A second paragraph about how you work, your stack, or what you are looking for next.",
                ],
                Stats = [new() { Value = "5+", Label = "years building" }, new() { Value = "20+", Label = "projects shipped" }],
                Socials =
                [
                    new() { Label = "GitHub", Url = "https://github.com/OmarOsama444" },
                    new() { Label = "LinkedIn", Url = "https://www.linkedin.com/in/omarosamah/" },
                ],
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
            });

            (string Lead, string Text)[] steps =
            [
                ("Understand the problem.", "I start by asking what success looks like before writing any code."),
                ("Sketch the smallest version.", "A rough working slice early beats a perfect plan late."),
                ("Build it properly.", "Typed, tested, accessible, and easy for the next person to change."),
                ("Ship and measure.", "Real users tell you more than any meeting."),
                ("Iterate.", "Keep what works, remove what does not."),
            ];
            db.Steps.AddRange(steps.Select((s, i) => new Step { Id = Guid.NewGuid(), Lead = s.Lead, Text = s.Text, SortOrder = i, CreatedAtUtc = now, UpdatedAtUtc = now }));

            (string Quote, string Name, string When)[] testimonials =
            [
                ("Replace this with a real quote from a client or colleague.", "Name", "Company, 2026"),
                ("Another short testimonial. Keep them to two or three lines.", "Name", "Company, 2025"),
                ("A third one. Delete this entry if you have fewer.", "Name", "Company, 2025"),
            ];
            db.Testimonials.AddRange(testimonials.Select((t, i) => new Testimonial { Id = Guid.NewGuid(), Quote = t.Quote, Name = t.Name, When = t.When, SortOrder = i, CreatedAtUtc = now, UpdatedAtUtc = now }));

            Project P(int order, string slug, string title, string client, string year, List<string> tags, string summary, List<string> body, bool featured, string? link = null) =>
                new() { Id = Guid.NewGuid(), Slug = slug, Title = title, Client = client, Year = year, Tags = tags, Summary = summary, Body = body, Featured = featured, Link = link, SortOrder = order, CreatedAtUtc = now, UpdatedAtUtc = now };
            db.Projects.AddRange(
                P(0, "sample-dashboard", "Analytics dashboard", "Sample client", "2026", ["Angular", "TypeScript", "Charts"],
                    "A real-time dashboard that replaced three spreadsheets and a weekly meeting.",
                    ["Describe the problem, what you built, and the result. Numbers help.", "Add as many paragraphs as you like."], true, "https://example.com"),
                P(1, "sample-api", "Booking API", "Sample client", "2025", [".NET", "SQL", "REST"],
                    "A booking backend handling thousands of reservations a day.", ["Describe this project here."], true),
                P(2, "sample-mobile", "Mobile companion app", "Side project", "2024", ["Ionic", "Angular"],
                    "A small app that does one thing well.", ["Describe this project here."], true),
                P(3, "sample-devops", "CI/CD pipeline", "Sample client", "2024", ["Docker", "GitHub Actions"],
                    "Cut deploy time from an hour to six minutes.", ["Describe this project here."], false));
        }

        await db.SaveChangesAsync();
    }
}
