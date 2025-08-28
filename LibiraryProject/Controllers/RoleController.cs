using LibiraryProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibiraryProject.Controllers
{
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> roleManager;
        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
       // [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
      //  [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(RoleViewModel newRole)
        {
            if (ModelState.IsValid)
            {
                IdentityRole Role = new IdentityRole();
                Role.Name = newRole.Name;
                IdentityResult Result = await roleManager.CreateAsync(Role);
                if (Result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                foreach (var Error in Result.Errors)
                {
                    ModelState.AddModelError(string.Empty, Error.Description);
                }
            }
            return View("Create", newRole);
        }
    }
}