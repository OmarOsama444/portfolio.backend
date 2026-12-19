using Domain.Entities;

namespace Application.Abstractions;

public interface IPasswordHasherService
{
    string Hash(AdminUser user, string password);
    bool Verify(AdminUser user, string password);
}
