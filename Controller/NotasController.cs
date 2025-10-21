using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeScribe.Data;
using SafeScribe.DTOs;
using SafeScribe.Models;
using System.Security.Claims;

namespace SafeScribe.Controllers
{
    /// <summary>
    /// Controlador responsável pela gestão de notas com controlo de acesso baseado em roles.
    /// </summary>
    [ApiController]
    [Route("api/v1/notas")]
    [Authorize]
    public class NotasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Construtor do controlador que injeta o contexto da base de dados.
        /// </summary>
        /// <param name="context">Contexto do Entity Framework.</param>
        public NotasController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Cria uma nova nota. Requer role de Editor ou Admin.
        /// O UserId é extraído do token JWT para garantir segurança.
        /// </summary>
        /// <param name="model">Dados da nota (title, content).</param>
        /// <returns>Confirmação de criação com o ID da nota.</returns>
        [HttpPost]
        [Authorize(Roles = "Editor,Admin")]
        public async Task<IActionResult> CreateNote([FromBody] NoteCreateDto model)
        {
            // Obtém o UserId a partir das claims do token (segurança crítica)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized("Utilizador não identificado");
            }

            var note = new Note
            {
                Title = model.Title,
                Content = model.Content,
                CreatedAt = DateTime.UtcNow,
                UserId = int.Parse(userIdClaim)
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Nota criada com sucesso", noteId = note.Id });
        }

        /// <summary>
        /// Obtém uma nota pelo ID. 
        /// Leitor e Editor só podem aceder às suas próprias notas. Admin pode aceder a qualquer nota.
        /// </summary>
        /// <param name="id">ID da nota.</param>
        /// <returns>Dados da nota ou erro 404/403.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNote(int id)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note == null)
            {
                return NotFound("Nota não encontrada");
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }

            // Lógica de autorização: Leitor e Editor só podem ver suas próprias notas
            if (userRole != UserRoles.Admin && note.UserId != int.Parse(userIdClaim))
            {
                return Forbid();
            }

            var response = new NoteResponseDto
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                CreatedAt = note.CreatedAt,
                UserId = note.UserId
            };

            return Ok(response);
        }

        /// <summary>
        /// Atualiza uma nota existente.
        /// Editor só pode atualizar as suas próprias notas. Admin pode atualizar qualquer nota.
        /// </summary>
        /// <param name="id">ID da nota.</param>
        /// <param name="model">Novos dados da nota (title, content).</param>
        /// <returns>Confirmação de atualização ou erro 404/403.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, [FromBody] NoteUpdateDto model)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note == null)
            {
                return NotFound("Nota não encontrada");
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }

            // Lógica de autorização: Editor só pode atualizar suas próprias notas
            if (userRole != UserRoles.Admin && note.UserId != int.Parse(userIdClaim))
            {
                return Forbid();
            }

            note.Title = model.Title;
            note.Content = model.Content;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Nota atualizada com sucesso" });
        }

        /// <summary>
        /// Apaga uma nota. Apenas utilizadores com role Admin podem apagar notas.
        /// </summary>
        /// <param name="id">ID da nota.</param>
        /// <returns>Confirmação de exclusão ou erro 404.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note == null)
            {
                return NotFound("Nota não encontrada");
            }

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Nota apagada com sucesso" });
        }
    }
}