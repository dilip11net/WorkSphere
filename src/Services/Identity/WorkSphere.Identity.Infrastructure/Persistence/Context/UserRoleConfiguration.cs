using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkSphere.Identity.Domain.Entities;

namespace WorkSphere.Identity.Infrastructure.Persistence.Context;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    /*
     Understand the relationships:
- Composite key prevents assigning the same role to a user twice.
- Deleting a user removes their role assignments.
- A role cannot be deleted while users are assigned to it.
     */

    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        // Composite primary key
        builder.HasKey(ur => new { ur.UserId, ur.RoleId });

        // User relationship
        builder.HasOne(ur => ur.User)
            .WithMany()
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Role relationship
        builder.HasOne(ur => ur.Role)
            .WithMany()
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}