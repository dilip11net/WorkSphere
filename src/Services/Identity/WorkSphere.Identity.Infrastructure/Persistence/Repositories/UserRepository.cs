using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WorkSphere.Identity.Application.Abstractions.Persistence;
using WorkSphere.Identity.Domain.Entities;
using WorkSphere.Identity.Infrastructure.Persistence.Context;

namespace WorkSphere.Identity.Infrastructure.Persistence.Repositories
{
    /*
    UserRepository implements the Application-layer interface.
    IdentityDbContext provides database access.
    FirstOrDefaultAsync() searches for a user by email.
    CancellationToken supports cancellation of database operations.
     */

    public class UserRepository(IdentityDbContext context) : IUserRepository
    {
        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await context.Users.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
        }

        public async Task<IReadOnlyList<string>> GetRolesAsync(Guid userId,CancellationToken cancellationToken = default)
        {
            return await context.UserRoles
                .Where(userRole => userRole.UserId == userId)
                .Select(userRole => userRole.Role.Name)
                .ToListAsync(cancellationToken);
        }
    }
}
