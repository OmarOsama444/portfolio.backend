using Domain.Abstractions;

namespace Domain.Entities;

/// <summary>Newsletter subscriber. Only confirmed subscribers receive mail.</summary>
public class Subscriber : Entity
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;          // normalized
    public bool Confirmed { get; set; }
    /// <summary>Random secret used in confirm and unsubscribe links.</summary>
    public string Token { get; set; } = string.Empty;
}
