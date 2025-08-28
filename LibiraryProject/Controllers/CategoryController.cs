using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibiraryProject.Controllers
{
    public class CategoryController : Controller
    {
        private readonly LibraryContext _context;

        public CategoryController(LibraryContext context) 
        {
            _context = context;
        }
        public IActionResult GetAllData()
        {
            var categories = _context.Categories.Include(c => c.BookCategories).ThenInclude(bc => bc.Book).ToList();
            return View(categories);
        }

        public IActionResult GetById(int id)
        {
            var category = _context.Categories
                          .Include(c => c.BookCategories)
                          .ThenInclude(bc => bc.Book)
                          .FirstOrDefault(c => c.Id == id);
            if (category == null) return NotFound();
            return View(category);
        }
    }
}
