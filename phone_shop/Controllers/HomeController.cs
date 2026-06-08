using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phone_shop.DB;
using phone_shop.Models;

namespace phone_shop.Controllers;

public class HomeController : Controller
{
    private readonly phone_shopDBContext _db;

    public HomeController(phone_shopDBContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var featured = await _db.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Where(product => product.Featured == true)
            .OrderByDescending(product => product.Id)
            .Take(8)
            .ToListAsync();

        if (featured.Count == 0)
        {
            featured = await _db.Products.AsNoTracking().Include(p => p.Category).Take(8).ToListAsync();
        }

        return View(featured);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
