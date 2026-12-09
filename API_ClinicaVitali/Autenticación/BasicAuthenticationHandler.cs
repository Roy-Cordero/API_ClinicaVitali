using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace API_ClinicaVitali.Autenticacion
{
    public class BasicAuthenticationHandler
        : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return Task.FromResult(
                    AuthenticateResult.Fail("Falta autenticación"));

            try
            {
                var header = Request.Headers["Authorization"].ToString();

                if (!header.StartsWith("Basic "))
                    return Task.FromResult(
                        AuthenticateResult.Fail("Autenticación inválida"));

                var encoded = header.Substring("Basic ".Length);
                var decoded = Encoding.UTF8.GetString(
                    Convert.FromBase64String(encoded));

                var partes = decoded.Split(':', 2);

                if (partes.Length != 2)
                    return Task.FromResult(
                        AuthenticateResult.Fail("Datos inválidos"));

                string usuario = partes[0];
                string contrasena = partes[1];

                if (usuario != "admin" || contrasena != "Clinica123")
                    return Task.FromResult(
                        AuthenticateResult.Fail("Usuario o contraseña incorrectos"));

                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, usuario)
                };

                var identidad = new ClaimsIdentity(claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identidad);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                return Task.FromResult(
                    AuthenticateResult.Success(ticket));
            }
            catch
            {
                return Task.FromResult(
                    AuthenticateResult.Fail("Autenticación inválida"));
            }
        }
    }
}
