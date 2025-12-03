using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineMart.Data;

namespace OnlineMart.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDBContext appDBContext;
        public OrderController( AppDBContext appDBContext)
        {
            this.appDBContext = appDBContext;
        }
        public IActionResult Orders()
        {
            // Check if vendor is logged in
            var userType = HttpContext.Session.GetString("UserType");
            if (userType != "Vendor")
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = appDBContext.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToList();

            return View(orders);
        }
        public IActionResult Approve(int id)
        {
            var order = appDBContext.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order != null && order.Status == "Pending")
            {
                // Reduce stock
                foreach (var item in order.OrderItems)
                {
                    if (item.Product.CurrentStock >= item.Qty)
                    {
                        item.Product.CurrentStock -= item.Qty;
                        appDBContext.Products.Update(item.Product);
                    }
                    else
                    {
                        TempData["Error"] = $"Not enough stock for {item.Product.Name}. Available: {item.Product.CurrentStock}";
                        return RedirectToAction("Orders");
                    }
                }

                order.Status = "Approved";
                appDBContext.Orders.Update(order);
                appDBContext.SaveChanges();
            }

            return RedirectToAction("Orders");
        }

        // Mark order as Delivered
        public IActionResult Deliver(int id)
        {
            var order = appDBContext.Orders.Find(id);
            if (order != null && order.Status == "Approved")
            {
                order.Status = "Delivered";
                appDBContext.Orders.Update(order);
                appDBContext.SaveChanges();
            }
            return RedirectToAction("Orders");
        }
    }
}
