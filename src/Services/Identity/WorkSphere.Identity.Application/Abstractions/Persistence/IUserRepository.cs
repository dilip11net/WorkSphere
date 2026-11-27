using WorkSphere.Identity.Domain.Entities;

namespace WorkSphere.Identity.Application.Abstractions.Persistence
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    }
}
