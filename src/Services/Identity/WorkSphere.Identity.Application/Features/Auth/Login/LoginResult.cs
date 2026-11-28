using System;
using System.Collections.Generic;
using System.Text;

namespace WorkSphere.Identity.Application.Features.Auth.Login
{
    /*
        LoginResponse: User information returned to Angular.
        LoginResult: Internal application result containing user information and the token.
     */
    public record LoginResult(
     LoginResponse User,
     string AccessToken
 );
}
