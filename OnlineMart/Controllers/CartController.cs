using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineMart.Data;
using OnlineMart.Models;

namespace OnlineMart.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDBContext appDBContext;
        public CartController(AppDBContext context)
        {
            appDBContext = context;
        }

        public IActionResult AddToCart(int productId)
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var existing = appDBContext.CartItems
                .FirstOrDefault(c => c.UserId == customerId && c.ProductId == productId);

            if (existing != null)
            {
                existing.Qty += 1;
            }
            else
            {
                var item = new CartItem
                {
                    UserId = customerId.Value,
                    ProductId = productId,
                    Qty = 1
                };
                appDBContext.CartItems.Add(item);
            }

            appDBContext.SaveChanges();
            return RedirectToAction("List", "Product");
        }

        // VIEW CART
        public IActionResult Cart()
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = appDBContext.CartItems
                .Where(c => c.UserId == customerId)
                .Include(c => c.Product)
                .ToList();

            return View(cartItems);
        }

        // REMOVE ITEM
        public IActionResult Remove(int id)
        {
            var item = appDBContext.CartItems.Find(id);

            if (item != null)
            {
                appDBContext.CartItems.Remove(item);
                appDBContext.SaveChanges();
            }

            return RedirectToAction("Cart");
        }

        public IActionResult Checkout()
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var cartItems = appDBContext.CartItems
                .Where(c => c.UserId == customerId)
                .Include(c => c.Product)
                .ToList();

            return View(cartItems);
        }

        [HttpPost]
        public IActionResult ProcessCheckout()
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var cartItems = appDBContext.CartItems
                .Where(c => c.UserId == customerId)
                .Include(c => c.Product)
                .ToList();

            if (!cartItems.Any())
                return RedirectToAction("Cart");

            // Helper: calculate discounted price
            //decimal GetDiscountedPrice(Product p)
            //{
            //    decimal price = p.Price;
            //    if (p.DiscountPercentage.HasValue)
            //        price -= price * (p.DiscountPercentage.Value / 100);
            //    if (p.DiscountAmount.HasValue)
            //        price -= p.DiscountAmount.Value;
            //    return price < 0 ? 0 : price;
            //}

            // Create Order
            var order = new Order
            {
                UserId = customerId.Value,
                OrderDate = DateTime.Now,
                TotalAmount = cartItems.Sum(c => c.Product.Price * c.Qty),
                Status = "Pending"
            };
            appDBContext.Orders.Add(order);
            appDBContext.SaveChanges();

            // Create OrderItems & Reduce Stock
            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Qty = item.Qty,
                    Price = item.Product.Price // GetDiscountedPrice(item.Product)
                };
                appDBContext.OrderItems.Add(orderItem);

                //// Reduce stock
                //item.Product.CurrentStock -= item.Qty;
                //if (item.Product.CurrentStock < 0) item.Product.CurrentStock = 0;
                //appDBContext.Products.Update(item.Product);
            }

            // Clear Cart
            appDBContext.CartItems.RemoveRange(cartItems);
            appDBContext.SaveChanges();

            return RedirectToAction("OrderSuccess", new { orderId = order.Id });
        }

        public IActionResult OrderSuccess(int orderId)
        {
            var order = appDBContext.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.Id == orderId);

            return View(order);
        }


    }
}
