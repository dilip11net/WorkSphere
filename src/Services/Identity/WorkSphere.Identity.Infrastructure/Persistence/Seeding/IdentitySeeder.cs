using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WorkSphere.Identity.Application.Abstractions.Security;
using WorkSphere.Identity.Domain.Entities;
using WorkSphere.Identity.Infrastructure.Persistence.Context;

namespace WorkSphere.Identity.Infrastructure.Persistence.Seeding;
public class IdentitySeeder
{
    private readonly IdentityDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;
    
    /*
     Why these dependencies?
    - IdentityDbContext: Reads and writes users and roles.
    - IPasswordHasher: Hashes the test user's password.
    - IConfiguration: Reads test-user credentials from User Secrets.
     */
    public IdentitySeeder(
        IdentityDbContext context,
        IPasswordHasher passwordHasher,
        IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }
    /*
     * What this method does:
1. Reads test-user details from configuration.
2. Checks whether the user already exists.
3. Finds the Employee role.
4. Hashes the password.
5. Creates the user and role assignment.
6. Saves both in one database operation.
     */
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var email = _configuration["SeedUser:Email"];
        var password = _configuration["SeedUser:Password"];
        var fullName = _configuration["SeedUser:FullName"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fullName))
        {
            throw new InvalidOperationException(
                "Test user configuration is missing.");
        }

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (existingUser is not null)
            return;

        var employeeRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == "Employee", cancellationToken);

        if (employeeRole is null)
            throw new InvalidOperationException("Employee role not found.");

        var passwordHash = _passwordHasher.HashPassword(password);

        var user = new User(email, passwordHash, fullName);

        _context.Users.Add(user);

        _context.UserRoles.Add(
            new UserRole(user.Id, employeeRole.Id));

        await _context.SaveChangesAsync(cancellationToken);
    }
}