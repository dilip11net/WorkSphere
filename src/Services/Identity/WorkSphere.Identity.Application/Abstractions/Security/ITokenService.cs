using WorkSphere.Identity.Domain.Entities;

namespace WorkSphere.Identity.Application.Abstractions.Security
{

    /*
     Why do we need this?

Our login handler will authenticate the user and request a token from ITokenService.
- Application defines the contract.
- Infrastructure implements JWT generation.
- API will eventually place the generated token in an HttpOnly cookie.
The JWT will not be returned in the JSON response.
     */


    public interface ITokenService
    {
        // Why a separate interface?
        // Application defines what it needs.
        // Infrastructure decides how JWT generation is implemented.
        // The handler doesn't need to know which JWT library is used.
        string GenerateAccessToken(
            User user,
            IReadOnlyList<string> roles
        );
    }
}
