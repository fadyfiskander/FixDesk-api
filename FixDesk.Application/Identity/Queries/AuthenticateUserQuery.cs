using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.DTOs;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Domain.Identity;
using FixDesk.Domain.Identity.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace FixDesk.Application.Identity.Queries
{
    // Login: null on any failure (unknown user, wrong password, inactive account).
    // The stored hash stays inside this flow; the returned DTO never carries it.
    public record AuthenticateUserQuery(string Username, string Password) : IRequest<AuthResult?>;

    public class AuthenticateUserQueryHandler(
        IUserRepository users,
        ITokenGenerator tokenGenerator,
        IPasswordHasher<User> passwordHasher)
        : IRequestHandler<AuthenticateUserQuery, AuthResult?>
    {
        public async Task<AuthResult?> Handle(AuthenticateUserQuery request, CancellationToken cancellationToken)
        {
            var user = await users.GetByUsernameAsync(request.Username.Trim(), cancellationToken);
            if (user is null)
                return null;

            var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verification == PasswordVerificationResult.Failed || !user.IsActive)
                return null;

            var tokenRequest = new TokenRequestModel(user.Id.Value, Enum.GetName(user.Role)
                ?? throw new ArgumentNullException("User role is cannot be null or empty"));

            var (token, expires) = tokenGenerator.GenerateToken(tokenRequest);

            return new AuthResult(token, expires);
        }
    }
}
