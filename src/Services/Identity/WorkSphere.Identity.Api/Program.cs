using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using WorkSphere.Identity.Api.Contracts.Auth;
using WorkSphere.Identity.Application.Features.Auth.Login;
using WorkSphere.Identity.Infrastructure;
using WorkSphere.Identity.Infrastructure.Persistence.Seeding;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);

//JWT Authentication configuration
var jwtSettings = builder.Configuration.GetSection("Jwt");
var signingKey = jwtSettings["SigningKey"]
    ?? throw new InvalidOperationException("JWT SigningKey is missing.");
var key = Convert.FromBase64String(signingKey);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(key),

            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies["worksphere_access_token"];

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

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
app.UseAuthentication();
app.UseAuthorization();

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
app.MapGet("/api/auth/me", (ClaimsPrincipal user) =>
{
    return Results.Ok(new
    {
        UserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value,
        Email = user.FindFirst(ClaimTypes.Email)?.Value,
        Name = user.FindFirst(ClaimTypes.Name)?.Value,
        Roles = user.FindAll(ClaimTypes.Role)
                    .Select(role => role.Value)
    });
})
.RequireAuthorization();

app.Run();

