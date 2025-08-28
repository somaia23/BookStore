using LibiraryProject.DTOs;
using LibiraryProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibiraryProject.Controllers.APIs.v1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IGenericRepo<Book> _repo;

        public BooksController(IGenericRepo<Book> repo)
        {
            _repo = repo;
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult<IEnumerable<BookDto>> GetAll()
        {
            var books = _repo.GetAll().ToList();
            var result = books.Select(b => new BookDto(b.Id, b.Title, b.PublishedYear, b.Price, b.AuthorId));
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public ActionResult<BookDto> GetById(int id)
        {
            var b = _repo.GetById(id);
            if (b == null) return NotFound();
            return Ok(new BookDto(b.Id, b.Title, b.PublishedYear, b.Price, b.AuthorId));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult<BookDto> Create([FromBody] CreateBookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var entity = new Book
            {
                Title = dto.Title,
                PublishedYear = dto.PublishedYear,
                Price = dto.Price,
                AuthorId = dto.AuthorId
            };

            _repo.Add(entity);
            _repo.Save();

            var result = new BookDto(entity.Id, entity.Title, entity.PublishedYear, entity.Price, entity.AuthorId);
            return CreatedAtAction(nameof(GetById),
                new { id = entity.Id, version = "1.0" }, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] CreateBookDto dto)
        {
            var existing = _repo.GetById(id);
            if (existing == null) return NotFound();

            existing.Title = dto.Title;
            existing.PublishedYear = dto.PublishedYear;
            existing.Price = dto.Price;
            existing.AuthorId = dto.AuthorId;

            _repo.Update(existing);
            _repo.Save();

            return NoContent();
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
