using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OnlineMart.Data;
using OnlineMart.Helper;
using OnlineMart.Models;
using System;

namespace OnlineMart.Controllers
{
    public class ProductController : Controller
    {
        public readonly AppDBContext appDBContext;
        private readonly IWebHostEnvironment _env;
        public ProductController(AppDBContext appDBContext , IWebHostEnvironment env)
        {
            this.appDBContext = appDBContext;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> List()
        { 
            var products = await appDBContext.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Categories = await appDBContext.Categories.ToListAsync();
            var products = await appDBContext.Products.ToListAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            ViewBag.Categories = await appDBContext.Categories.ToListAsync();
            return View("AddEdit",new Product());
        }
        [HttpPost]
        public async Task<IActionResult> Add(Product product, IFormFile ImageFile)
        {
            ViewBag.Categories = await appDBContext.Categories.ToListAsync();

            ModelState.Remove("ImagePath");

            if (!ModelState.IsValid)
                return View("AddEdit", product);

            product.ImagePath = ImageHelper.UploadImage(ImageFile, _env);

            if (product.ImagePath == null)
            {
                // If image is required, show error
                ModelState.AddModelError("ImageFile", "Product image is required.");
                return View("AddEdit", product);
            }

            appDBContext.Products.Add(product);
            await appDBContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await appDBContext.Products.FindAsync(id);
            ViewBag.Categories = await appDBContext.Categories.ToListAsync();
            if (product == null)
            {
                return NotFound();
            }
            return View("AddEdit", product);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Product product, IFormFile ImageFile)
        {

            ViewBag.Categories = await appDBContext.Categories.ToListAsync();

            ModelState.Remove("ImagePath");
            ModelState.Remove("product.ImagePath");


            if (!ModelState.IsValid)
                return View("AddEdit", product);

            // Load existing product to get old ImagePath
            var existing = await appDBContext.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == product.Id);

            if (existing == null)
                return NotFound();

            // If no new file uploaded → keep old path
            product.ImagePath = ImageHelper.UploadImage(ImageFile, _env, existing.ImagePath);

            appDBContext.Products.Update(product);
            await appDBContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
