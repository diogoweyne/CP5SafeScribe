using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeScribe.DTOs;
using SafeScribe.Services;
using System.IdentityModel.Tokens.Jwt;

namespace SafeScribe.Controllers
{
    /// <summary>
    /// Controlador responsável pela autenticação de utilizadores.
    /// </summary>
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly ITokenBlacklistService _blacklistService;

        /// <summary>
        /// Construtor do controlador que injeta o serviço de tokens.
        /// </summary>
        /// <param name="tokenService">Serviço para geração e validação de tokens JWT.</param>
        /// <param name="blacklistService">Serviço de blacklist de tokens.</param>
        public AuthController(ITokenService tokenService, ITokenBlacklistService blacklistService)
        {
            _tokenService = tokenService;
            _blacklistService = blacklistService;
        }

        /// <summary>
        /// Regista um novo utilizador no sistema.
        /// </summary>
        /// <param name="model">Dados do utilizador (username, password, role).</param>
        /// <returns>Confirmação de registo ou erro se o utilizador já existe.</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto model)
        {
            var user = await _tokenService.RegisterUserAsync(model.Username, model.Password, model.Role);

            if (user == null)
            {
                return BadRequest("Utilizador já existe");
            }

            return Ok(new { message = "Utilizador registado com sucesso", userId = user.Id });
        }

        /// <summary>
        /// Autentica um utilizador e retorna um token JWT.
        /// </summary>
        /// <param name="model">Credenciais do utilizador (username, password).</param>
        /// <returns>Token JWT se as credenciais forem válidas, ou erro 401 se inválidas.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            var token = await _tokenService.LoginAsync(model.Username, model.Password);

            if (token == null)
            {
                return Unauthorized("Credenciais inválidas");
            }

            return Ok(new LoginResponseDto { Token = token });
        }
    }
}