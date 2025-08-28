using LibiraryProject.Helpers;
using LibiraryProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace LibiraryProject.Controllers
{
    public class CartController : Controller
    {
 

        private readonly LibraryContext _context;

        public CartController(LibraryContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            return View(cart);
        }
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCartFromSession();  
            var bookToRemove = cart.FirstOrDefault(b => b.Id == id);
            if (bookToRemove != null)
            {
                cart.Remove(bookToRemove);     
                SaveCartToSession(cart);       
            }
            return RedirectToAction("Index"); 
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
          
            HttpContext.Session.Remove("Cart");

            return Json(new { success = true });
        }

        public IActionResult AddToCart(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            var cart = GetCartFromSession();
            cart.Add(book);
            SaveCartToSession(cart);

            return RedirectToAction("Index");
        }
 
        private List<Book> GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            return string.IsNullOrEmpty(cartJson)
                ? new List<Book>()
                : JsonConvert.DeserializeObject<List<Book>>(cartJson);
        }
        

        private void SaveCartToSession(List<Book> cart)
        {
            var cartJson = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString("Cart", cartJson);
        }
    }


}
