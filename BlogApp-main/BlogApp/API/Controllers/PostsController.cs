using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BlogApp.Application.DTOs.Post;
using BlogApp.Application.Interfaces;
using BlogApp.Domain.Exceptions;

namespace BlogApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        /// <summary>
        /// Obtener todos los posts (público)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetAll()
        {
            var posts = await _postService.GetAllAsync();
            return Ok(posts);
        }

        /// <summary>
        /// Obtener un post por ID (público)
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<PostDto>> GetById(int id)
        {
            var post = await _postService.GetByIdAsync(id);
            return Ok(post);
        }

        /// <summary>
        /// Obtener posts por autor (público)
        /// </summary>
        [HttpGet("author/{authorId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetByAuthorId(int authorId)
        {
            try
            {
                var posts = await _postService.GetByAuthorIdAsync(authorId);
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Obtener posts por categoría (público)
        /// </summary>
        [HttpGet("category/{category}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetByCategory(string category)
        {
            var posts = await _postService.GetByCategoryAsync(category);
            return Ok(posts);
        }

        /// <summary>
        /// Crear un nuevo post (requiere autenticación)
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<PostDto>> Create([FromBody] CreatePostDto dto)
        {
            try
            {
                var post = await _postService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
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
        /// Actualizar un post (requiere autenticación)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<PostDto>> Update(int id, [FromBody] UpdatePostDto dto)
        {
            try
            {
                var post = await _postService.UpdateAsync(id, dto);
                return Ok(post);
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
        /// Eliminar un post (requiere autenticación y rol Admin)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Author")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _postService.DeleteAsync(id);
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