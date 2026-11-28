using Microsoft.EntityFrameworkCore;
using WorkSphere.Identity.Domain.Entities;

namespace WorkSphere.Identity.Infrastructure.Persistence.Context
{
    public class IdentityDbContext(
    DbContextOptions<IdentityDbContext> options
) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
        }
    }
}
