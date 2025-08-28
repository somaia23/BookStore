using LibiraryProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibiraryProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IGenericRepo<Book> _bookRepo;
        private readonly IGenericRepo<Author> _authorRepo;
        private readonly IGenericRepo<Category> _categoryRepo;
        private readonly IGenericRepo<BookCategory> _bookCategoryRepo;

        public AdminController(
            IGenericRepo<Book> bookRepo,
            IGenericRepo<Author> authorRepo,
            IGenericRepo<Category> categoryRepo,
            IGenericRepo<BookCategory> bookCategoryRepo)
        {
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
            _categoryRepo = categoryRepo;
            _bookCategoryRepo = bookCategoryRepo;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult AddBook()
        {
            var categories = _categoryRepo.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            var authors = _authorRepo.GetAll();
            ViewBag.Authors = new SelectList(authors, "Id", "Name");
            
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult AddBook(Book book, int CategoryId)
        {
            // إعادة تعبئة الـ ViewBag في حالة وجود خطأ في البيانات المدخلة
            var categories = _categoryRepo.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");

            var authors = _authorRepo.GetAll();
            ViewBag.Authors = new SelectList(authors, "Id", "Name");

            if (ModelState.IsValid)
            {
                
                _bookRepo.Add(book);

            
                var bookCategory = new BookCategory
                {
                    BookId = book.Id,
                    CategoryId = CategoryId
                };

                _bookCategoryRepo.Add(bookCategory);

           
                return RedirectToAction("GetAllData", "Book");
            }

          
            return View(book);
        }

        public IActionResult DeleteBook(int id)
        {
            var book = new Book { Id = id };
            _bookRepo.Delete(book);
            return RedirectToAction("GetAllData", "Book");
        }


        [HttpGet]
        public IActionResult EditBook(int id)
        {
            var book = _bookRepo.GetById(id);
            if (book == null)
            {
                return NotFound();
            }

           
            var authors = _authorRepo.GetAll();
            var categories = _categoryRepo.GetAll();

            ViewBag.Authors = new SelectList(authors, "Id", "Name", book.AuthorId);
            ViewBag.Categories = new SelectList(categories, "Id", "Name");

           
            return View(book);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult EditBook(Book book)
        {
          
            var authors = _authorRepo.GetAll();
            var categories = _categoryRepo.GetAll();
            ViewBag.Authors = new SelectList(authors, "Id", "Name", book.AuthorId);
            ViewBag.Categories = new SelectList(categories, "Id", "Name");

            if (ModelState.IsValid)
            {
                _bookRepo.Edit(book);

               
                return RedirectToAction("GetAllData", "Book");
            }

            return View(book);
        }
        public IActionResult AddAuthor()
        {
            return View();
        }

        [HttpPost] 
        public IActionResult AddAuthor1(Author author)
        {
            _authorRepo.Add(author);
            return RedirectToAction("GetAllData", "Author");
        }

        public IActionResult DeleteAuthor(int id)
        {
            var author = new Author { Id = id };
            _authorRepo.Delete(author);
            return RedirectToAction("GetAllData", "Author");
        }
    }
}