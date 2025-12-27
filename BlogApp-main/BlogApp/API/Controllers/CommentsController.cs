using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BlogApp.Application.DTOs.Comment;
using BlogApp.Application.Interfaces;
using BlogApp.Domain.Exceptions;

namespace BlogApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        /// <summary>
        /// Obtener todos los comentarios (público)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetAll()
        {
            var comments = await _commentService.GetAllAsync();
            return Ok(comments);
        }

        /// <summary>
        /// Obtener un comentario por ID (público)
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<CommentDto>> GetById(int id)
        {
            var comment = await _commentService.GetByIdAsync(id);
            return Ok(comment);
        }

        /// <summary>
        /// Obtener comentarios de un post (público)
        /// </summary>
        [HttpGet("post/{postId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetByPostId(int postId)
        {
            try
            {
                var comments = await _commentService.GetByPostIdAsync(postId);
                return Ok(comments);

            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Obtener comentarios por estado (requiere autenticación - moderación)
        /// </summary>
        [HttpGet("status/{status}")]
        [Authorize(Roles = "Admin,Author")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetByStatus(string status)
        {
            try
            {
                var comments = await _commentService.GetByStatusAsync(status);
                return Ok(comments);
            }
            catch (BusinessRuleException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Obtener comentarios por rango de fechas (requiere autenticación)
        /// </summary>
        [HttpGet("date-range")]
        [Authorize(Roles = "Admin,Author")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var comments = await _commentService.GetByDateRangeAsync(startDate, endDate);
                return Ok(comments);
            }
            catch (BusinessRuleException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Crear un comentario (público - permite comentarios de invitados)
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<CommentDto>> Create([FromBody] CreateCommentDto dto)
        {
            try
            {
                var comment = await _commentService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = comment.Id }, comment);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (BusinessRuleException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Actualizar un comentario (requiere autenticación)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<CommentDto>> Update(int id, [FromBody] UpdateCommentDto dto)
        {
            try
            {
                var comment = await _commentService.UpdateAsync(id, dto);
                return Ok(comment);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (BusinessRuleException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Aprobar un comentario (requiere autenticación - solo Admin/Author)
        /// </summary>
        [HttpPatch("{id}/approve")]
        [Authorize(Roles = "Admin,Author")]
        public async Task<ActionResult<CommentDto>> Approve(int id)
        {
            try
            {
                var comment = await _commentService.ApproveAsync(id);
                return Ok(comment);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (BusinessRuleException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Eliminar un comentario (requiere autenticación - solo Admin/Author)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Author")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _commentService.DeleteAsync(id);
                return NoContent();
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (BusinessRuleException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}