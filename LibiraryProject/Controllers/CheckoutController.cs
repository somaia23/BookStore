using LibiraryProject;
using LibiraryProject.Models;
using LibiraryProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Claims;

[Authorize] 
public class CheckoutController : Controller
{
    private readonly LibraryContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public CheckoutController(LibraryContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /Checkout/Index
    [HttpGet]
    public IActionResult Index()
    {
        var books = GetCartFromSession();
        if (books == null || books.Count == 0)
        {
            TempData["CartMsg"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var vm = BuildCheckoutVMFromCart(books);
        return View(vm);
    }

    // POST: /Checkout/Index
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model)
    {
        var books = GetCartFromSession();
        if (books == null || books.Count == 0)
        {
            TempData["CartMsg"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var summary = BuildCheckoutVMFromCart(books);
        model.CartLines = summary.CartLines;
        model.Total = summary.Total;

        if (!ModelState.IsValid)
            return View(model);

        // ✅ الحصول على User ID من Identity بدلاً من Session
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return RedirectToAction("Login", "Account");
        }

       
        var order = new Order
        {
            CustomerName = model.CustomerName,
            Email = model.Email,
            Phone = model.Phone,
            Address = model.Address,
            PaymentMethod = model.PaymentMethod,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = model.Total,
            UserId = currentUser.Id 
        };

        foreach (var line in model.CartLines)
        {
            order.Items.Add(new OrderItem
            {
                BookId = line.BookId,
                Quantity = line.Quantity
            });
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        
        HttpContext.Session.Remove("Cart");

        return RedirectToAction("Confirmation", new { id = order.Id });
    }

    // GET: /Checkout/Confirmation/5
    [HttpGet]
    public async Task<IActionResult> Confirmation(int id)
    {
        
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var order = _context.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Book)
            .FirstOrDefault(o => o.Id == id && o.UserId == currentUser.Id);

        if (order == null)
            return NotFound();

        return View(order);
    }

    // ===== Helpers =====
    private List<Book> GetCartFromSession()
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        return string.IsNullOrEmpty(cartJson)
            ? new List<Book>()
            : JsonConvert.DeserializeObject<List<Book>>(cartJson);
    }

    private CheckoutViewModel BuildCheckoutVMFromCart(List<Book> books)
    {
        var lines = books
            .GroupBy(b => b.Id)
            .Select(g =>
            {
                var first = g.First();
                return new CartLine
                {
                    BookId = first.Id,
                    Title = first.Title,
                    Price = first.Price,
                    Quantity = g.Count()
                };
            })
            .ToList();

        return new CheckoutViewModel
        {
            CartLines = lines,
            Total = lines.Sum(x => x.Price * x.Quantity)
        };
    }
}