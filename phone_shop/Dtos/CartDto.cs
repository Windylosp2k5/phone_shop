namespace phone_shop.Dtos
{
    public class CartDto
    {
        public phone_shop.Models.Product? Item { get; set; }
        public int Quantity { get; set; }
    }
}
