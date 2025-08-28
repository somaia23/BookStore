using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibiraryProject.Controllers
{
    [Authorize] 
    public class OrderController : Controller
    {
        private readonly LibraryContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public OrderController(LibraryContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> MyOrders()
        {
            // ✅ الحصول على المستخدم الحالي من Identity
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // ✅ جلب الطلبات باستخدام Identity User ID
            var orders = _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Book)
                .Where(o => o.UserId == currentUser.Id) // استخدام string User ID
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        // ✅ إضافة action لعرض تفاصيل طلب محدد
        public async Task<IActionResult> OrderDetails(int id)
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
            {
                return NotFound();
            }

            return View(order);
        }
    }
}