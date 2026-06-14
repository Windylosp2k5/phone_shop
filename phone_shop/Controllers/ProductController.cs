using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phone_shop.DB;

namespace phone_shop.Controllers;

public class ProductController : Controller
{
    private readonly phone_shopDBContext _db;

    public ProductController(phone_shopDBContext db) => _db = db;

    public async Task<IActionResult> Index(string? keyword, int? categoryId)
    {
        var query = _db.Products.AsNoTracking().Include(product => product.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(product => product.Name != null && product.Name.Contains(keyword));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == categoryId);
        }

        ViewBag.Keyword = keyword;
        ViewBag.CategoryId = categoryId;
        ViewBag.Categories = await _db.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync();
        return View(await query.OrderByDescending(product => product.Id).ToListAsync());
    }

    [Route("/Product/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var hasId = int.TryParse(slug, out var id);
        var product = await _db.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Slug == slug || (hasId && item.Id == id));

        return product is null ? NotFound() : View(product);
    }

}
