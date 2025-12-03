using Microsoft.AspNetCore.Mvc;
using OnlineMart.Data;

namespace OnlineMart.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDBContext appDBContext;
        public AccountController(AppDBContext appDBContext)
        {
            this.appDBContext = appDBContext;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Models.LoginVM loginVM)
        {
            var user = appDBContext.Users
                .FirstOrDefault(u => u.UserName == loginVM.UserName && u.Password == loginVM.Password);
            if (user == null)
            {
                ViewBag.Error = "Invalid Credentials";
                return View(loginVM);
            }
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.UserName);
            HttpContext.Session.SetString("UserType", user.UserType);

            // Redirect Based on UserType
            if (user.UserType == "Admin")
            {
                return RedirectToAction("Index", "User");
            }
            else if (user.UserType == "Vendor")
            {
                return RedirectToAction("Index", "Product");
            }
            else if (user.UserType == "Customer")
            {
                return RedirectToAction("List", "Product");
            }

            return RedirectToAction("Login");

        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
