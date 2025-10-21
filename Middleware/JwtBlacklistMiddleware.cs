using System.IdentityModel.Tokens.Jwt;
using SafeScribe.Services;

namespace SafeScribe.Middleware
{
    /// <summary>
    /// Middleware que verifica se o token JWT está na blacklist.
    /// Deve ser executado após o middleware de autenticação.
    /// </summary>
    public class JwtBlacklistMiddleware
    {
        private readonly RequestDelegate _next;

        /// <summary>
        /// Construtor do middleware.
        /// </summary>
        /// <param name="next">Próximo middleware no pipeline.</param>
        public JwtBlacklistMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Processa a requisição verificando se o token está na blacklist.
        /// </summary>
        /// <param name="context">Contexto HTTP da requisição.</param>
        /// <param name="blacklistService">Serviço de blacklist injetado.</param>
        public async Task InvokeAsync(HttpContext context, ITokenBlacklistService blacklistService)
        {
            // Verifica se o utilizador está autenticado
            if (context.User.Identity?.IsAuthenticated == true)
            {
                // Extrai a claim JTI (JWT ID) do token
                var jti = context.User.Claims
                    .FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;

                if (!string.IsNullOrEmpty(jti))
                {
                    // Verifica se o token está na blacklist
                    if (await blacklistService.IsBlacklistedAsync(jti))
                    {
                        // Interrompe a requisição e retorna 401
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsync("Token inválido ou revogado");
                        return;
                    }
                }
            }

            // Continua para o próximo middleware
            await _next(context);
        }
    }
}