using LibiraryProject.DTOs;
using LibiraryProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibiraryProject.Controllers.APIs.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthorsApiController : ControllerBase
    {
        private readonly IGenericRepo<Author> _repo;

        public AuthorsApiController(IGenericRepo<Author> repo)
        {
            _repo = repo;
        }
        [AllowAnonymous]
        [HttpGet]
        public ActionResult<IEnumerable<AuthorDto>> GetAll()
        {
            var authors = _repo.GetAll().ToList();
            var result = authors.Select(a => new AuthorDto(a.Id, a.Name, a.Books?.Count ?? 0));
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public ActionResult<AuthorDto> GetById(int id)
        {
            var a = _repo.GetById(id);
            if (a == null) return NotFound();

            var dto = new AuthorDto(a.Id, a.Name, a.Books?.Count ?? 0);
            return Ok(dto);
        }

     
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult<AuthorDto> Create([FromBody] CreateAuthorDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var entity = new Author { Name = dto.Name };
            _repo.Add(entity);
            _repo.Save();

            var result = new AuthorDto(entity.Id, entity.Name, 0);
            return CreatedAtAction(nameof(GetById),
              new { id = entity.Id, version = "1.0" }, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] CreateAuthorDto dto)
    
        {
            var existing = _repo.GetById(id);
            if (existing == null) return NotFound();

            existing.Name = dto.Name;
            _repo.Update(existing);
            _repo.Save();

            return Ok();
        }
        
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var existing = _repo.GetById(id);
            if (existing == null) return NotFound();

            _repo.Delete(existing);
            _repo.Save();

            return NoContent();
        }
    }
}