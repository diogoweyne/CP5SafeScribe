using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SafeScribe.Data;
using SafeScribe.Models;

namespace SafeScribe.Services
{
    /// <summary>
    /// Serviço responsável pela autenticação, registo de utilizadores e geração de tokens JWT.
    /// </summary>
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Construtor que injeta as dependências necessárias.
        /// </summary>
        /// <param name="configuration">Configurações da aplicação.</param>
        /// <param name="context">Contexto da base de dados.</param>
        public TokenService(IConfiguration configuration, ApplicationDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        /// <summary>
        /// Regista um novo utilizador no sistema com senha em hash.
        /// </summary>
        /// <param name="username">Nome de utilizador.</param>
        /// <param name="password">Senha em texto plano.</param>
        /// <param name="role">Role do utilizador (Leitor, Editor, Admin).</param>
        /// <returns>Utilizador criado ou null se já existir.</returns>
        public async Task<User?> RegisterUserAsync(string username, string password, string role)
        {
            // Verifica se o utilizador já existe
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return null;
            }

            // Gera o hash da senha usando BCrypt
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            // Cria o novo utilizador
            var user = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                Role = role
            };

            // Salva na base de dados
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        /// <summary>
        /// Autentica um utilizador e gera um token JWT se as credenciais forem válidas.
        /// </summary>
        /// <param name="username">Nome de utilizador.</param>
        /// <param name="password">Senha em texto plano.</param>
        /// <returns>Token JWT ou null se as credenciais forem inválidas.</returns>
        public async Task<string?> LoginAsync(string username, string password)
        {
            // Busca o utilizador pelo username
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            // Se o utilizador não existir, retorna null
            if (user == null)
            {
                return null;
            }

            // Verifica se a senha está correta usando BCrypt
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                return null;
            }

            // Gera e retorna o token JWT
            return GenerateToken(user);
        }

        /// <summary>
        /// Gera um token JWT com as claims do utilizador.
        /// </summary>
        /// <param name="user">Utilizador autenticado.</param>
        /// <returns>Token JWT em formato string.</returns>
        public string GenerateToken(User user)
        {
            // Lê as configurações do JWT do appsettings.json
            var key = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            // Cria a chave de segurança
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Define as claims (reivindicações) essenciais do token
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Cria o token JWT
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            // Retorna o token como string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}