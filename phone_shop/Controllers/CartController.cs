using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phone_shop.DB;
using phone_shop.Extensions;
using phone_shop.Models;

namespace phone_shop.Controllers;

[Route("cart")]
public class CartController : Controller
{
    private const string CartKey = "ShoppingCart";
    private const string LastOrderKey = "LastOrderId";
    private readonly phone_shopDBContext _db;

    public CartController(phone_shopDBContext db) => _db = db;

    [HttpGet("")]
    public IActionResult Index() => View(GetCart());

    [HttpPost("add")]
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

    [HttpPost("update")]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(cartItem => cartItem.ProductId == productId);
        if (item is null)
        {
            TempData["Error"] = "Product was not found in your cart.";
            return RedirectToAction(nameof(Index));
        }

        if (quantity <= 0)
        {
            cart.Remove(item);
            TempData["Success"] = "Product removed from cart.";
        }
        else
        {
            item.Quantity = Math.Clamp(quantity, 1, 99);
            TempData["Success"] = "Cart updated successfully.";
        }

        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("remove")]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(item => item.ProductId == productId);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("checkout")]
    public IActionResult Checkout()
    {
        var cart = GetCart();
        if (cart.Count == 0)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        return View(new CheckoutViewModel { CartItems = cart });
    }

    [HttpPost("place-order")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
    {
        var cart = GetCart();
        model.CartItems = cart;

        if (cart.Count == 0)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(model.CustomerName))
        {
            ModelState.AddModelError(nameof(model.CustomerName), "Please enter your full name.");
        }
        if (string.IsNullOrWhiteSpace(model.Phone))
        {
            ModelState.AddModelError(nameof(model.Phone), "Please enter your phone number.");
        }
        if (string.IsNullOrWhiteSpace(model.Address))
        {
            ModelState.AddModelError(nameof(model.Address), "Please enter your delivery address.");
        }
        if (!PaymentMethods.All.Contains(model.PaymentMethod))
        {
            ModelState.AddModelError(nameof(model.PaymentMethod), "Please select a valid payment method.");
        }

        if (!ModelState.IsValid)
        {
            return View(nameof(Checkout), model);
        }

        var order = new Order
        {
            CustomerName = model.CustomerName.Trim(),
            Phone = model.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
            Address = model.Address.Trim(),
            Note = string.IsNullOrWhiteSpace(model.Note) ? null : model.Note.Trim(),
            TotalAmount = cart.Sum(item => item.Total),
            PaymentMethod = model.PaymentMethod,
            PaymentStatus = "Unpaid",
            Items = cart.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.Name,
                Photo = item.Photo,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                LineTotal = item.Total
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        HttpContext.Session.Remove(CartKey);
        HttpContext.Session.SetInt32(LastOrderKey, order.Id);
        return RedirectToAction(nameof(OrderSuccess));
    }

    [HttpGet("order-success")]
    public async Task<IActionResult> OrderSuccess()
    {
        var orderId = HttpContext.Session.GetInt32(LastOrderKey);
        if (orderId is null)
        {
            return RedirectToAction(nameof(Index));
        }

        var order = await _db.Orders
            .AsNoTracking()
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.Id == orderId);

        return order is null ? NotFound() : View(order);
    }

    private List<CartItem> GetCart() => HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? [];
    private void SaveCart(List<CartItem> cart) => HttpContext.Session.SetObject(CartKey, cart);
}
