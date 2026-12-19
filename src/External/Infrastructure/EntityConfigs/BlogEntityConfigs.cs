using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfigs;

public class UserEntityConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.GoogleId).IsUnique().HasFilter("[GoogleId] IS NOT NULL");
        builder.HasIndex(x => x.FacebookId).IsUnique().HasFilter("[FacebookId] IS NOT NULL");
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.DisplayName).HasMaxLength(60);
        builder.Property(x => x.SecurityStamp).HasMaxLength(64);
        builder.Property(x => x.GoogleId).HasMaxLength(128);
        builder.Property(x => x.FacebookId).HasMaxLength(128);
        builder.Property(x => x.AvatarUrl).HasMaxLength(500);
    }
}

public class BlogPostEntityConfig : IEntityTypeConfiguration<BlogPost>
{
    public void Configure(EntityTypeBuilder<BlogPost> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => new { x.Published, x.PublishedAtUtc });
        builder.Property(x => x.Slug).HasMaxLength(150);
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.Subtitle).HasMaxLength(300);
        builder.Property(x => x.CoverImage).HasMaxLength(500);
    }
}

public class CommentEntityConfig : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Body).HasMaxLength(2000);
        builder.HasIndex(x => new { x.PostId, x.CreatedAtUtc });
        builder.HasOne(x => x.Post).WithMany().HasForeignKey(x => x.PostId).OnDelete(DeleteBehavior.Cascade);
        // Users are never deleted; NoAction also avoids SQL Server's "multiple cascade paths" error.
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Comment>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.NoAction);
    }
}

public class PostReactionEntityConfig : IEntityTypeConfiguration<PostReaction>
{
    public void Configure(EntityTypeBuilder<PostReaction> builder)
    {
        builder.HasKey(x => new { x.PostId, x.UserId });
        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        builder.HasOne<BlogPost>().WithMany().HasForeignKey(x => x.PostId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
    }
}

public class CommentReactionEntityConfig : IEntityTypeConfiguration<CommentReaction>
{
    public void Configure(EntityTypeBuilder<CommentReaction> builder)
    {
        builder.HasKey(x => new { x.CommentId, x.UserId });
        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        builder.HasOne<Comment>().WithMany().HasForeignKey(x => x.CommentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
    }
}

public class SubscriberEntityConfig : IEntityTypeConfiguration<Subscriber>
{
    public void Configure(EntityTypeBuilder<Subscriber> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Token).IsUnique();
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.Token).HasMaxLength(64);
    }
}
