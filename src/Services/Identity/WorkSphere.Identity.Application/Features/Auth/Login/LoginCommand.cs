using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using MediatR;

namespace WorkSphere.Identity.Application.Features.Auth.Login
{
    public record LoginCommand(
    string Email,
    string Password
) : IRequest<LoginResult> ;
}
