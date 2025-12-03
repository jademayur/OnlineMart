using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineMart.Data;
using OnlineMart.Models;

namespace OnlineMart.Controllers
{
    public class PurchaseController : Controller
    {
        private readonly AppDBContext appDBContext;

        public PurchaseController(AppDBContext appDBContext)
        {
            this.appDBContext = appDBContext;
        }
        public IActionResult Add()
        {
            ViewBag.Products = appDBContext.Products.ToList();
            var model = new PurchaseVM();
            model.Items.Add(new PurchaseItemVM()); // Start with 1 row
            return View(model);
        }

        // POST: Add Purchase
        [HttpPost]
        public IActionResult Add(PurchaseVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Products = appDBContext.Products.ToList();
                return View(model);
            }

            var purchase = new Purchase
            {
                PurchaseDate = System.DateTime.Now
            };
            appDBContext.Purchases.Add(purchase);
            appDBContext.SaveChanges(); // Save first to get PurchaseId

            decimal totalAmount = 0;

            foreach (var item in model.Items)
            {
                if (item.Quantity <= 0) continue;

                var product = appDBContext.Products.Find(item.ProductId);
                if (product != null)
                {
                    // Update stock
                    product.CurrentStock += item.Quantity;
                    //product.OpeningStock += item.Quantity;
                    appDBContext.Products.Update(product);

                    // Save purchase item
                    var purchaseItem = new PurchaseItem
                    {
                        PurchaseId = purchase.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        PricePerUnit = item.PricePerUnit
                    };
                    totalAmount += purchaseItem.TotalAmount;
                    appDBContext.PurchaseItems.Add(purchaseItem);
                }
            }

            purchase.TotalAmount = totalAmount;
            appDBContext.Purchases.Update(purchase);
            appDBContext.SaveChanges();

            return RedirectToAction("List");
        }

        // GET: List Purchases
        public IActionResult List()
        {
            var purchases = appDBContext.Purchases
                .Include(p => p.PurchaseItems)
                .ThenInclude(pi => pi.Product)
                .OrderByDescending(p => p.PurchaseDate)
                .ToList();

            return View(purchases);
        }
    }
}
