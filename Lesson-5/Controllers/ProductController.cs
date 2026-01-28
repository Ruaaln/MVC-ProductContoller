using System.Text.RegularExpressions;
using Lesson_5.Models;
using Lesson_5.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;

namespace Lesson_5.Controllers;

public class ProductController : Controller
{

    #region add defolt data for testing 
    private static readonly List<ProductCatagori> groups = new()
{
    new ProductCatagori { Id = 1, Name = "Süd məhsulları", Description = "Süd, qatıq, pendir, kərə yağı və s." },
    new ProductCatagori { Id = 2, Name = "Ət və toyuq", Description = "Dana, qoyun, toyuq və hazır ət məhsulları" },
    new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz", Description = "Təzə meyvə və tərəvəzlər" },
    new ProductCatagori { Id = 4, Name = "Un məmulatları", Description = "Çörək, un, makaron, düyü və s." },
    new ProductCatagori { Id = 5, Name = "İçkilər", Description = "Su, şirə, çay, qəhvə və s." }
};

    private static List<Product> products = new List<Product>
{
    new Product { Id = 1, Name = "Süd", Price = 1.20m, Description = "1 litr təbii süd", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 1, Name = "Süd məhsulları" } },
    new Product { Id = 2, Name = "Qatıq", Price = 1.60m, Description = "1 litr qatıq", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 1, Name = "Süd məhsulları" } },
    new Product { Id = 3, Name = "Kərə yağı", Price = 6.50m, Description = "200 qram kərə yağı", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 1, Name = "Süd məhsulları" } },
    new Product { Id = 4, Name = "Ağ pendir", Price = 5.80m, Description = "Ağ pendir 500 qram", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 1, Name = "Süd məhsulları" } },
    new Product { Id = 5, Name = "Kəsmik", Price = 3.40m, Description = "Kəsmik 400 qram", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 1, Name = "Süd məhsulları" } },

    new Product { Id = 6, Name = "Toyuq filesi", Price = 7.90m, Description = "1 kq toyuq filesi", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 2, Name = "Ət və toyuq" } },
    new Product { Id = 7, Name = "Toyuq budu", Price = 6.70m, Description = "1 kq toyuq budu", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 2, Name = "Ət və toyuq" } },
    new Product { Id = 8, Name = "Dana əti", Price = 15.50m, Description = "1 kq dana əti", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 2, Name = "Ət və toyuq" } },
    new Product { Id = 9, Name = "Qoyun əti", Price = 16.80m, Description = "1 kq qoyun əti", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 2, Name = "Ət və toyuq" } },
    new Product { Id = 10, Name = "Sosiska", Price = 4.90m, Description = "Toyuq sosiska 500 qram", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 2, Name = "Ət və toyuq" } },

    new Product { Id = 11, Name = "Kartof", Price = 1.10m, Description = "1 kq kartof", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },
    new Product { Id = 12, Name = "Soğan", Price = 0.90m, Description = "1 kq soğan", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },
    new Product { Id = 13, Name = "Pomidor", Price = 2.40m, Description = "1 kq pomidor", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },
    new Product { Id = 14, Name = "Xiyar", Price = 2.20m, Description = "1 kq xiyar", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },
    new Product { Id = 15, Name = "Alma", Price = 1.90m, Description = "1 kq alma", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },
    new Product { Id = 16, Name = "Banan", Price = 3.10m, Description = "1 kq banan", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },
    new Product { Id = 17, Name = "Portağal", Price = 2.00m, Description = "1 kq portağal", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },
    new Product { Id = 18, Name = "Limon", Price = 2.80m, Description = "1 kq limon", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },
    new Product { Id = 19, Name = "Yerkökü", Price = 1.30m, Description = "1 kq yerkökü", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },
    new Product { Id = 20, Name = "Kələm", Price = 1.00m, Description = "1 ədəd kələm", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 3, Name = "Meyvə və tərəvəz" } },

    new Product { Id = 21, Name = "Çörək", Price = 0.60m, Description = "Təzə çörək", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },
    new Product { Id = 22, Name = "Un", Price = 2.30m, Description = "2 kq buğda unu", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },
    new Product { Id = 23, Name = "Makaron", Price = 1.40m, Description = "500 q makaron", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },
    new Product { Id = 24, Name = "Düyü", Price = 4.20m, Description = "1 kq ağ düyü", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },
    new Product { Id = 25, Name = "Bulgur", Price = 2.70m, Description = "1 kq bulqur", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },
    new Product { Id = 26, Name = "Yulaf", Price = 3.60m, Description = "Yulaf lopası 500 qram", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },
    new Product { Id = 27, Name = "Qarabaşaq", Price = 3.90m, Description = "Qarabaşaq 800 qram", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },
    new Product { Id = 28, Name = "Vermişel", Price = 1.20m, Description = "Vermişel 400 qram", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },
    new Product { Id = 29, Name = "Quru maya", Price = 0.90m, Description = "Quru maya 11 qram", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },
    new Product { Id = 30, Name = "Şəkər tozu", Price = 1.80m, Description = "1 kq şəkər", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 4, Name = "Un məmulatları" } },

    new Product { Id = 31, Name = "Su", Price = 0.70m, Description = "1.5 litr su", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 5, Name = "İçkilər" } },
    new Product { Id = 32, Name = "Şirə", Price = 3.20m, Description = "Meyvə şirəsi 1 litr", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 5, Name = "İçkilər" } },
    new Product { Id = 33, Name = "Qara çay", Price = 7.90m, Description = "Qara çay 250 qram", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 5, Name = "İçkilər" } },
    new Product { Id = 34, Name = "Qəhvə", Price = 9.40m, Description = "Türk qəhvəsi 250 qram", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 5, Name = "İçkilər" } },
    new Product { Id = 35, Name = "Ayran", Price = 1.10m, Description = "Ayran 1 litr", CreatedAt = DateTime.Now, ProductCatagori = new ProductCatagori { Id = 5, Name = "İçkilər" } }
};

    #endregion


    [HttpGet]
    public IActionResult Index(string? q, decimal? minPrice, decimal? maxPrice, int? categoryId)
    {
        ViewBag.categories = groups;

        var list = products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var s = q.Trim().ToLower();
            list = list.Where(p =>
                (p.Name ?? "").ToLower().Contains(s) ||
                (p.Description ?? "").ToLower().Contains(s)
            );
        }

        if (minPrice.HasValue)
            list = list.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            list = list.Where(p => p.Price <= maxPrice.Value);

        if (categoryId.HasValue)
            list = list.Where(p => p.ProductCatagori.Id == categoryId.Value);

        var productVM = list.Select(p => new AllProductVM
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Description = p.Description,
            ProductCatagori = p.ProductCatagori
        }).ToList();

        return View(productVM);
    }




    [HttpGet]
    public IActionResult AddProduct()
    {
        ViewBag.groups = groups;
        return View(new AddProductVM());
    }

    [HttpPost]
    public IActionResult AddProduct(AddProductVM model)
    {
        ViewBag.groups = groups;

        if (!ModelState.IsValid)
            return View(model);

        var cat = groups.FirstOrDefault(x => x.Id == model.ProductCatagoriId);

        var product = new Product
        {
            Id = products.Count + 1,
            Name = model.Name,
            Price = model.Price,
            Description = model.Description,
            CreatedAt = DateTime.Now,
            ProductCatagori = cat ?? new ProductCatagori { Id = model.ProductCatagoriId!.Value }
        };

        products.Add(product);

        return RedirectToAction("index");
    }




    [HttpGet]
    public IActionResult Detail(int id)
    {
        var p = products.FirstOrDefault(x => x.Id == id);
        if (p == null) return RedirectToAction("Index");

        var vm = new AllProductVM
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Description = p.Description,
            ProductCatagori = p.ProductCatagori
        };

        return View(vm);
    }



    [HttpGet]
    public IActionResult Deleted(int id)
    {
        var p = products.FirstOrDefault(x => x.Id == id);
        if (p == null) return NotFound();

        products.Remove(p);

        return RedirectToAction("index");
    }

}
