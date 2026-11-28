using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkSphere.Identity.Application.Abstractions.Persistence;
using WorkSphere.Identity.Infrastructure.Persistence.Context;
using WorkSphere.Identity.Infrastructure.Persistence.Repositories;
using WorkSphere.Identity.Application.Abstractions.Security;
using WorkSphere.Identity.Infrastructure.Security;
using WorkSphere.Identity.Infrastructure.Persistence.Seeding;

namespace WorkSphere.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<IdentityDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("IdentityDatabase")
            ));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IdentitySeeder>();
        return services;
    }
}

