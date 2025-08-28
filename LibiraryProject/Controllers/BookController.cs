using LibiraryProject.Models;
using LibiraryProject.ViewModels.Books;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
namespace LibiraryProject.Controllers

{

    public class BookController : Controller
    {
        private readonly IGenericRepo<Book> bookRepository;

        public BookController(IGenericRepo<Book> bookRepository)
        {
            this.bookRepository = bookRepository;
        }
        public IActionResult Index()
        {
            var books = bookRepository.GetAllBooksWithDetails();

            return View(books);
        }

        public IActionResult GetAllData()
        {
            var books = bookRepository.GetAllBooksWithDetails();

            var viewModel = new allBooks
            {
                Books = books.ToList(),
                Title = "All Books Info"
            };

            return View(viewModel);
        }

        public IActionResult GetById(int id)
        {
            var repo = bookRepository as GenericRepo<Book>;
            var book = repo.GetByIdWithIncludes(id, b => b.Author);

            if (book == null)
            {
                var errorViewModel = new BookWithIDViewModel
                {
                    ErrorMessage = "Book Not Found",
                    PageTitle = "Error"
                };
                return View(errorViewModel);
            }
            var viewModel = new BookWithIDViewModel
            {
                Id = book.Id,
                Title = book.Title,
                PublishedYear = book.PublishedYear,
                AuthorName = book.Author?.Name,
                PageTitle = "Required Book Info"
            };
            return View(viewModel);
        }



        public IActionResult SearchBooks(string searchTerm)
        {
            var repo = bookRepository as GenericRepo<Book>;
            IEnumerable<Book> books;

            if (string.IsNullOrEmpty(searchTerm))
            {
                books = repo.GetAllWithIncludes(b => b.Author);
            }
            else
            {
                books = repo.FindWithIncludes(
                    b => b.Title.Contains(searchTerm) ||
                         (b.Author != null && b.Author.Name.Contains(searchTerm)),
                    b => b.Author
                );
            }

            return PartialView("_BooksPartial", books.ToList());
        }
       
        public IActionResult Error()
        {
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}