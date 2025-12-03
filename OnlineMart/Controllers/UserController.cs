using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineMart.Data;
using OnlineMart.Models;

namespace OnlineMart.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDBContext appDBContext;
        public UserController(AppDBContext appDBContext)
        {
            this.appDBContext = appDBContext;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await appDBContext.Users.ToListAsync();
            return View(users);
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View("AddEdit", new User());
        }

        [HttpPost]
        public async Task<IActionResult> Add(Models.User user)
        {
            if (ModelState.IsValid)
            {

                await appDBContext.Users.AddAsync(user);
                await appDBContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(user);

        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = appDBContext.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return View("AddEdit", user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Models.User user)
        {
            appDBContext.Users.Update(user);
            await appDBContext.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var user = appDBContext.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            appDBContext.Users.Remove(user);
            await appDBContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Orders()
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId == null)
            {
                return RedirectToAction("Login", "Account"); // Not logged in
            }

            var orders = appDBContext.Orders
                .Where(o => o.UserId == customerId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToList();

            return View(orders);
        }
    }
}
