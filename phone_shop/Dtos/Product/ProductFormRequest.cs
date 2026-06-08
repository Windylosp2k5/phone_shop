using System.ComponentModel.DataAnnotations;

namespace phone_shop.Dtos.Product;

public class ProductFormRequest
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a product name.")]
    [StringLength(200)]
    public string? Name { get; set; }

    public string? Description { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative.")]
    public decimal? Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Sale price must be non-negative.")]
    public decimal? PriceSale { get; set; }

    public IFormFile? Photo { get; set; }
    public string? ExistingPhoto { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    public int? CategoryId { get; set; }

    public bool Featured { get; set; }
}
