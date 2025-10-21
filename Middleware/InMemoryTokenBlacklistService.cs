using System.Collections.Concurrent;

namespace SafeScribe.Services
{
    /// <summary>
    /// Implementação em memória do serviço de blacklist de tokens.
    /// Utiliza ConcurrentDictionary para garantir thread-safety.
    /// </summary>
    public class InMemoryTokenBlacklistService : ITokenBlacklistService
    {
        // ConcurrentDictionary garante operações thread-safe
        private readonly ConcurrentDictionary<string, DateTime> _blacklist = new();

        /// <summary>
        /// Adiciona um token à blacklist com a data/hora atual.
        /// </summary>
        /// <param name="jti">Identificador único do token.</param>
        public Task AddToBlacklistAsync(string jti)
        {
            _blacklist.TryAdd(jti, DateTime.UtcNow);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Verifica se o token está presente na blacklist.
        /// </summary>
        /// <param name="jti">Identificador único do token.</param>
        /// <returns>True se o token estiver na blacklist.</returns>
        public Task<bool> IsBlacklistedAsync(string jti)
        {
            return Task.FromResult(_blacklist.ContainsKey(jti));
        }
    }
}