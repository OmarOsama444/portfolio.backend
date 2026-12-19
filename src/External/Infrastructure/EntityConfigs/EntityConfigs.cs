using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfigs;

public class ProfileEntityConfig : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.Role).HasMaxLength(100);
        builder.Property(x => x.Headline).HasMaxLength(300);
        builder.Property(x => x.Intro).HasMaxLength(2000);
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.ComplexCollection(x => x.Stats, b => b.ToJson());
        builder.ComplexCollection(x => x.Socials, b => b.ToJson());
    }
}

public class ProjectEntityConfig : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.SortOrder);
        builder.Property(x => x.Slug).HasMaxLength(100);
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.Client).HasMaxLength(200);
        builder.Property(x => x.Year).HasMaxLength(20);
        builder.Property(x => x.Summary).HasMaxLength(1000);
        builder.Property(x => x.Image).HasMaxLength(500);
        builder.Property(x => x.Link).HasMaxLength(500);
    }
}

public class TestimonialEntityConfig : IEntityTypeConfiguration<Testimonial>
{
    public void Configure(EntityTypeBuilder<Testimonial> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Quote).HasMaxLength(1000);
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.When).HasMaxLength(100);
    }
}

public class StepEntityConfig : IEntityTypeConfiguration<Step>
{
    public void Configure(EntityTypeBuilder<Step> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Lead).HasMaxLength(200);
        builder.Property(x => x.Text).HasMaxLength(1000);
    }
}

public class AdminUserEntityConfig : IEntityTypeConfiguration<AdminUser>
{
    public void Configure(EntityTypeBuilder<AdminUser> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Email).IsUnique();
        builder.Property(x => x.Email).HasMaxLength(256);
    }
}
