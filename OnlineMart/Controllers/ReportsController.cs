using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineMart.Data;
using OnlineMart.Models;

namespace OnlineMart.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDBContext appDBContext;
        public ReportsController(AppDBContext appDBContext)
        {
            this.appDBContext = appDBContext;
        }

        public IActionResult StockReport()
        {
            // Fetch all products
            var products = appDBContext.Products.ToList();

            var purchaseItems = appDBContext.PurchaseItems
                .Include(pi => pi.Product)
                .ToList();

            var report = products.Select(product =>
            {
                var itemPurchases = purchaseItems
                    .Where(p => p.ProductId == product.Id)
                    .ToList();

                decimal avgPrice = 0;

                if (itemPurchases.Any())
                {
                    decimal totalAmount = itemPurchases.Sum(x => x.Quantity * x.PricePerUnit);
                    decimal totalQty = itemPurchases.Sum(x => x.Quantity);

                    avgPrice = totalQty > 0 ? totalAmount / totalQty : 0;
                }

                return new StockReportVM
                {
                    ProductName = product.Name,
                    CurrentStock = product.CurrentStock,
                    AvgPrice = avgPrice
                };

            }).ToList();

            return View(report);
        }
    }
}
