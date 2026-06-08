using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phone_shop.DB;
using phone_shop.Models;

namespace phone_shop.Areas.Admin.Controllers;

[Area("Admin")]
public class CategoryController : Controller
{
    private readonly phone_shopDBContext _db;
    public CategoryController(phone_shopDBContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync());

    public IActionResult Create() => View("Form", new Category());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid) return View("Form", category);
        category.Name = category.Name?.Trim();
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Category created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        return category is null ? NotFound() : View("Form", category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", category);
        _db.Update(category);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Category updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.Include(item => item.Products).FirstOrDefaultAsync(item => item.Id == id);
        if (category is null) return NotFound();
        if (category.Products.Count > 0)
        {
            TempData["Error"] = "Cannot delete a category that still contains products.";
            return RedirectToAction(nameof(Index));
        }
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Category deleted.";
        return RedirectToAction(nameof(Index));
    }
}
