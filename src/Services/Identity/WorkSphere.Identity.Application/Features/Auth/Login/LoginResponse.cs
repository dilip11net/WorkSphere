using System;
using System.Collections.Generic;
using System.Text;

namespace WorkSphere.Identity.Application.Features.Auth.Login
{
    public record LoginResponse(
    Guid UserId,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles
    );
}
