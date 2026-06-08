using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using phone_shop.DB;
using phone_shop.Dtos.Product;
using phone_shop.Helpers;
using phone_shop.Models;

namespace phone_shop.Areas.Admin.Controllers;

[Area("Admin")]
public class ProductController : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private readonly phone_shopDBContext _db;
    private readonly IWebHostEnvironment _environment;

    public ProductController(phone_shopDBContext db, IWebHostEnvironment environment)
    {
        _db = db;
        _environment = environment;
    }

    public async Task<IActionResult> Index(string? keyword)
    {
        var query = _db.Products.AsNoTracking().Include(product => product.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(product => product.Name != null && product.Name.Contains(keyword));
        }
        ViewBag.Keyword = keyword;
        return View(await query.OrderByDescending(product => product.Id).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products.AsNoTracking().Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == id);
        return product is null ? NotFound() : View(product);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View("Form", new ProductFormRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormRequest request)
    {
        ValidatePhoto(request.Photo);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(request.CategoryId);
            return View("Form", request);
        }

        var product = new Product
        {
            Name = request.Name?.Trim(),
            Slug = await CreateUniqueSlugAsync(request.Name),
            Description = request.Description,
            Price = request.Price,
            PriceSale = request.PriceSale,
            CategoryId = request.CategoryId,
            Featured = request.Featured,
            Photo = await SavePhotoAsync(request.Photo)
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        await LoadCategoriesAsync(product.CategoryId);
        return View("Form", new ProductFormRequest
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            PriceSale = product.PriceSale,
            CategoryId = product.CategoryId,
            Featured = product.Featured == true,
            ExistingPhoto = product.Photo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormRequest request)
    {
        if (id != request.Id) return BadRequest();
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        ValidatePhoto(request.Photo);
        if (!ModelState.IsValid)
        {
            request.ExistingPhoto = product.Photo;
            await LoadCategoriesAsync(request.CategoryId);
            return View("Form", request);
        }

        product.Name = request.Name?.Trim();
        product.Slug = await CreateUniqueSlugAsync(request.Name, product.Id);
        product.Description = request.Description;
        product.Price = request.Price;
        product.PriceSale = request.PriceSale;
        product.CategoryId = request.CategoryId;
        product.Featured = request.Featured;

        if (request.Photo is not null)
        {
            DeleteUploadedPhoto(product.Photo);
            product.Photo = await SavePhotoAsync(request.Photo);
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        DeleteUploadedPhoto(product.Photo);
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Product deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(int? selectedId = null)
    {
        ViewBag.CategoryId = new SelectList(
            await _db.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync(),
            "Id", "Name", selectedId);
    }

    private void ValidatePhoto(IFormFile? photo)
    {
        if (photo is null) return;
        if (photo.Length > 5 * 1024 * 1024)
            ModelState.AddModelError(nameof(ProductFormRequest.Photo), "Image must be smaller than 5 MB.");
        if (!AllowedExtensions.Contains(Path.GetExtension(photo.FileName).ToLowerInvariant()))
            ModelState.AddModelError(nameof(ProductFormRequest.Photo), "Only JPG, PNG, WEBP and GIF images are allowed.");
    }

    private async Task<string?> SavePhotoAsync(IFormFile? photo)
    {
        if (photo is null || photo.Length == 0) return null;
        var folder = Path.Combine(_environment.WebRootPath, "images");
        Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(photo.FileName).ToLowerInvariant()}";
        await using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
        await photo.CopyToAsync(stream);
        return $"/images/{fileName}";
    }

    private void DeleteUploadedPhoto(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !path.StartsWith("/images/", StringComparison.OrdinalIgnoreCase)) return;
        var file = Path.Combine(_environment.WebRootPath, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(file)) System.IO.File.Delete(file);
    }

    private async Task<string> CreateUniqueSlugAsync(string? name, int? excludingId = null)
    {
        var baseSlug = SlugHelper.Create(name);
        var slug = baseSlug;
        var suffix = 2;
        while (await _db.Products.AnyAsync(product => product.Slug == slug && product.Id != excludingId))
            slug = $"{baseSlug}-{suffix++}";
        return slug;
    }
}
