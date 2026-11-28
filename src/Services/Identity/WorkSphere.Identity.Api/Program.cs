using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkSphere.Identity.Api.Contracts.Auth;
using WorkSphere.Identity.Application.Features.Auth.Login;
using WorkSphere.Identity.Infrastructure;
using WorkSphere.Identity.Infrastructure.Persistence.Seeding;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);

// MediatR scans the Application assembly and discovers LoginCommandHandler. When the API sends a LoginCommand, MediatR can locate its handler.
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(LoginCommand).Assembly)
);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider
        .GetRequiredService<IdentitySeeder>();

    await seeder.SeedAsync();
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/api/auth/login", async (
    LoginRequest request,
    ISender sender,
    HttpContext context) =>
{
    var command = new LoginCommand(
        request.Email,
        request.Password
    );

    try
    {
        var result = await sender.Send(command);

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTimeOffset.UtcNow.AddMinutes(15),
            Path = "/"
        };

        context.Response.Cookies.Append(
            "worksphere_access_token",
            result.AccessToken,
            cookieOptions
        );

        return Results.Ok(result.User);
    }
    catch (UnauthorizedAccessException)
    {
        return Results.Unauthorized();
    }


});


app.Run();

