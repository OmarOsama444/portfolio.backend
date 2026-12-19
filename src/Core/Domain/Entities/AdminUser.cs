using Domain.Abstractions;

namespace Domain.Entities;

public class AdminUser : Entity
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
