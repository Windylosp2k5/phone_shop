using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phone_shop.Models;

[Table("Categories")]
public class Category
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a category name.")]
    [StringLength(200)]
    [Column(TypeName = "nvarchar(200)")]
    public string? Name { get; set; }

    public string? Description { get; set; }

    [Column(TypeName = "nvarchar(200)")]
    public string? Photo { get; set; }

    public ICollection<Product> Products { get; set; } = [];
}
