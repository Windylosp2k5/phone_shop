using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phone_shop.DB;
using phone_shop.Extensions;
using phone_shop.Models;

namespace phone_shop.Controllers;

public class CartController : Controller
{
    private const string CartKey = "ShoppingCart";
    private readonly phone_shopDBContext _db;

    public CartController(phone_shopDBContext db) => _db = db;

    public IActionResult Index() => View(GetCart());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(item => item.Id == productId);
        if (product is null)
        {
            return NotFound();
        }

        var cart = GetCart();
        var cartItem = cart.FirstOrDefault(item => item.ProductId == productId);
        quantity = Math.Clamp(quantity, 1, 99);

        if (cartItem is null)
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name ?? "Product",
                Photo = product.Photo,
                UnitPrice = product.PriceSale ?? product.Price ?? 0,
                Quantity = quantity
            });
        }
        else
        {
            cartItem.Quantity = Math.Min(99, cartItem.Quantity + quantity);
        }

        SaveCart(cart);
        TempData["Success"] = "Product added to cart.";
        return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? Redirect(returnUrl)
            : RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(cartItem => cartItem.ProductId == productId);
        if (item is not null)
        {
            if (quantity <= 0) cart.Remove(item);
            else item.Quantity = Math.Min(quantity, 99);
            SaveCart(cart);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(item => item.ProductId == productId);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Checkout()
    {
        if (GetCart().Count == 0)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        HttpContext.Session.Remove(CartKey);
        TempData["Success"] = "Order placed successfully. Thank you!";
        return RedirectToAction(nameof(Index));
    }

    private List<CartItem> GetCart() => HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? [];
    private void SaveCart(List<CartItem> cart) => HttpContext.Session.SetObject(CartKey, cart);
}
