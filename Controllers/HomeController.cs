using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Cogent_Web_Services.Models;

namespace Cogent_Web_Services.Controllers;

public class HomeController : Controller
{
    private static List<Product> products = new List<Product>();
    private static int nextId = 1;

    public IActionResult Index()
    {
        return View(products);
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        product.Id = nextId++;
        product.DateAdded = DateTime.Now;

        products.Add(product);

        return Json(new
        {
            success = true,
            id = product.Id,
            name = product.Name,
            category = product.Category,
            price = product.Price,
            stockQuantity = product.StockQuantity,
            description = product.Description,
            imageUrl = product.ImageUrl,
            dateAdded = product.DateAdded
        });
    }


    [HttpPost]
    public IActionResult Edit(Product product)
    {
        var existing = products.FirstOrDefault(p => p.Id == product.Id);
        if (existing == null)
            return NotFound();

        existing.Name = product.Name;
        existing.Category = product.Category;
        existing.Price = product.Price;
        existing.StockQuantity = product.StockQuantity;
        existing.Description = product.Description;
        existing.ImageUrl = product.ImageUrl;

        return Json(new
        {
            success = true,
            product = existing
        });
    }


    [HttpPost]
    public IActionResult Delete(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound();

        products.Remove(product);
        return Json(new { success = true });
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Json(products);
    }

}
