using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MonAppIdentity.Models;

namespace MonAppIdentity.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult UserManagement()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }
    }
}