using LibiraryProject.ViewModels.BookCategories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibiraryProject.Controllers
{
    public class BookCategoryController : Controller
    {
        private readonly LibraryContext _context;

        public BookCategoryController(LibraryContext context) // هنا الـ context جاي من DI
        {
            _context = context;
        }
        public IActionResult GetAllData()
        {
            var bookCategories = _context.BookCategories
                .Include(bc => bc.Book)
                .Include(bc => bc.Category)
                .ToList();

            
            var viewModel = new ViewModels.BookCategories.allBookCategories
            {
                BookCategories = bookCategories
            };

            ViewData["Title"] = "All Book Categories Info";
            ViewBag.uniqueBooks = bookCategories.Select(bc => bc.BookId).Distinct().Count();
            return View(viewModel);
        }

        public IActionResult GetById(int bookId, int categoryId)
        {
            var bookCategory = _context.BookCategories
                .Include(bc => bc.Book)
                .Include(bc => bc.Category)
                .FirstOrDefault(bc => bc.BookId == bookId && bc.CategoryId == categoryId);

            if (bookCategory == null)
            {
                ViewData["Error"] = "Not Found";
                return NotFound();
            }

            var viewModel = new bookCategoriesByID
            {
                BookCategory = bookCategory
            };

            ViewData["Title"] = "A Specific Book & Category ";

            return View(viewModel);
        }
    }
}