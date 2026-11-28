using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using WorkSphere.Identity.Application.Abstractions.Persistence;
using WorkSphere.Identity.Application.Abstractions.Security;

namespace WorkSphere.Identity.Application.Features.Auth.Login
{
    public class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService
    )
    : IRequestHandler<LoginCommand, LoginResult>
    {
        public async Task<LoginResult> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
        {
            // Authentication logic will go here.

            var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }
            var isPasswordValid = passwordHasher.VerifyPassword(request.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password."
                );
            }

            var roles = await userRepository.GetRolesAsync(user.Id, cancellationToken);

            var accessToken = tokenService.GenerateAccessToken(user, roles);

            var loginResponse = new LoginResponse(
                user.Id,
                user.Email,
                user.FullName,
                roles
            );

            return new LoginResult(loginResponse, accessToken);
        }
    }
}
