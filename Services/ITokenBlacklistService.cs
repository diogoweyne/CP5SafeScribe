namespace SafeScribe.Services
{
    /// <summary>
    /// Interface para o serviço de blacklist de tokens JWT.
    /// </summary>
    public interface ITokenBlacklistService
    {
        /// <summary>
        /// Adiciona um token à blacklist usando seu JTI (JWT ID).
        /// </summary>
        /// <param name="jti">Identificador único do token (JWT ID).</param>
        Task AddToBlacklistAsync(string jti);

        /// <summary>
        /// Verifica se um token está na blacklist.
        /// </summary>
        /// <param name="jti">Identificador único do token (JWT ID).</param>
        /// <returns>True se o token estiver na blacklist, False caso contrário.</returns>
        Task<bool> IsBlacklistedAsync(string jti);
    }
}