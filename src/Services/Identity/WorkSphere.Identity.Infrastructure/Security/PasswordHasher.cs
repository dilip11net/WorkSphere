using Microsoft.AspNetCore.Identity;
using WorkSphere.Identity.Application.Abstractions.Security;
using WorkSphere.Identity.Domain.Entities;

namespace WorkSphere.Identity.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    private readonly Microsoft.AspNetCore.Identity.PasswordHasher<User> _hasher = new();

    public string HashPassword(string password)
    {
        return _hasher.HashPassword(null!, password);
    }
    public bool VerifyPassword(string password, string passwordHash)
    {
        var result = _hasher.VerifyHashedPassword(
            null!,
            passwordHash,
            password
        );

        return result != PasswordVerificationResult.Failed;
    }

}