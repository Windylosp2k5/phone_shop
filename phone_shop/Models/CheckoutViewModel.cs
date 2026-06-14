using System.ComponentModel.DataAnnotations;

namespace phone_shop.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(150)]
    [Display(Name = "Full name")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your phone number.")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20)]
    [Display(Name = "Phone number")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Please enter your delivery address.")]
    [StringLength(500)]
    [Display(Name = "Delivery address")]
    public string Address { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Order note")]
    public string? Note { get; set; }

    [Required(ErrorMessage = "Please select a payment method.")]
    [Display(Name = "Payment method")]
    public string PaymentMethod { get; set; } = PaymentMethods.CashOnDelivery;

    public IReadOnlyList<CartItem> CartItems { get; set; } = [];

    public decimal TotalAmount => CartItems.Sum(item => item.Total);
}

public static class PaymentMethods
{
    public const string PayPal = "PayPal";
    public const string CashOnDelivery = "CashOnDelivery";
    public const string BankCard = "BankCard";

    public static readonly IReadOnlySet<string> All =
        new HashSet<string> { PayPal, CashOnDelivery, BankCard };

    public static string GetDisplayName(string paymentMethod) => paymentMethod switch
    {
        PayPal => "PayPal",
        BankCard => "Bank card",
        _ => "Cash on delivery"
    };
}
