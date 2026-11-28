using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkSphere.Identity.Domain.Entities;

namespace WorkSphere.Identity.Infrastructure.Persistence.Context;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(r => r.Name)
            .IsUnique();

        builder.Property(r => r.Description)
            .HasMaxLength(256);

        builder.HasData(
        new
        {
            Id = Guid.Parse("a1000000-0000-0000-0000-000000000001"),
            Name = "Admin",
            Description = "Organization administrator"
        },
        new
        {
            Id = Guid.Parse("a1000000-0000-0000-0000-000000000002"),
            Name = "Employee",
            Description = "Standard employee"
        }
);
    }
}