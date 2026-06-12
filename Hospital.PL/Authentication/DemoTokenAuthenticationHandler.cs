using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace Hospital.PL.Authentication
{
    public class DemoTokenAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "DemoBearer";
        private const string TokenPrefix = "demo-token:";

        public DemoTokenAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder) : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(HeaderNames.Authorization, out var authorizationHeader))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var authorizationValue = authorizationHeader.ToString().Trim();
            var token = authorizationValue;

            if (authorizationValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = authorizationValue["Bearer ".Length..].Trim();
            }

            if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = token["Bearer ".Length..].Trim();
            }
            if (!token.StartsWith(TokenPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(AuthenticateResult.Fail("Invalid demo token."));
            }

            var role = token[TokenPrefix.Length..].Trim();
            if (!IsSupportedRole(role))
            {
                return Task.FromResult(AuthenticateResult.Fail("Unsupported role."));
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, role.ToLowerInvariant() + "-user"),
                new Claim(ClaimTypes.Name, role + " user"),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, SchemeName);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, SchemeName);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }

        private static bool IsSupportedRole(string role)
        {
            return role is "Administrator" or "Manager" or "Registered";
        }
    }
}
