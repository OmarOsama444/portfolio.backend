using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public virtual DbSet<Profile> Profiles { get; set; }
    public virtual DbSet<Project> Projects { get; set; }
    public virtual DbSet<Testimonial> Testimonials { get; set; }
    public virtual DbSet<Step> Steps { get; set; }
    public virtual DbSet<AdminUser> AdminUsers { get; set; }
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<BlogPost> BlogPosts { get; set; }
    public virtual DbSet<Comment> Comments { get; set; }
    public virtual DbSet<PostReaction> PostReactions { get; set; }
    public virtual DbSet<CommentReaction> CommentReactions { get; set; }
    public virtual DbSet<Subscriber> Subscribers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(AssemblyRefrence.Assembly);
    }
}
