using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Sprint1.Security
{
    public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
    {
        public const string DefaultScheme = "ApiKey";
    }

    public class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationOptions>
    {
        public const string ApiKeyHeaderName = "X-API-KEY";
        private readonly IConfiguration _configuration;

        #pragma warning disable CS0618
        public ApiKeyAuthenticationHandler(IOptionsMonitor<ApiKeyAuthenticationOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock, IConfiguration configuration)
            : base(options, logger, encoder, clock)
        #pragma warning restore CS0618
        {
            _configuration = configuration;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            {
                return Task.FromResult(AuthenticateResult.Fail("API Key não fornecida."));
            }

            var configuredKey = _configuration.GetValue<string>("ApiKey:Key");
            if (string.IsNullOrEmpty(configuredKey) || configuredKey != extractedApiKey)
            {
                return Task.FromResult(AuthenticateResult.Fail("API Key inválida."));
            }

            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, "ApiClient") };
            var identity = new ClaimsIdentity(claims, Options.ClaimsIssuer);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
