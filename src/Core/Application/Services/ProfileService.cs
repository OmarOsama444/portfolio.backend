using Application.Abstractions;
using Application.Dtos.Requests;
using Application.Exceptions;
using Domain.Entities;

namespace Application.Services;

public class ProfileService(IGenericRepository<Profile, int> profiles, IUnitOfWork unitOfWork)
{
    public async Task<Profile> Update(ProfileRequest r, CancellationToken ct)
    {
        var p = await profiles.GetById(Profile.SingletonId) ?? throw new NotFoundException("PROFILE_NOT_FOUND");
        p.Name = r.Name;
        p.Role = r.Role;
        p.Headline = r.Headline;
        p.Intro = r.Intro;
        p.Available = r.Available;
        p.Email = r.Email;
        p.About = r.About;
        p.Stats = r.Stats;
        p.Socials = r.Socials;
        p.UpdatedAtUtc = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return p;
    }
}
