using LibiraryProject.ViewModels;
using LibiraryProject.ViewModels.Authors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibiraryProject.Controllers
{
    public class AuthorController : Controller
    {
        private readonly LibraryContext _context;

        public AuthorController(LibraryContext context) // هنا الـ context جاي من DI
        {
            _context = context;
        }
        public IActionResult GetAllData()
        {
            var authors = _context.Authors
                .Include(a => a.Books)
                .ToList();

            var viewModel = new allAuthors
            {
                Authors = authors,
                Title = "All Authors Information"
            };

            return View(viewModel);
        }
        public IActionResult GetById(int id)
        {
            var author = _context.Authors
                .Include(a => a.Books)
                .FirstOrDefault(a => a.Id == id);

            if (author == null) return NotFound();

            var viewModel = new authorWithID
            {
                Id = author.Id,  // Added ID here
                Name = author.Name,
                BookTitles = author.Books.Select(b => b.Title).ToList()
            };

            return View(viewModel);
        }
    }
}
