using System;
using System.Collections.Generic;
using System.Text;

namespace WorkSphere.Identity.Application.Features.Auth.Login
{
    public record LoginCommand(
    string Email,
    string Password
);
}
