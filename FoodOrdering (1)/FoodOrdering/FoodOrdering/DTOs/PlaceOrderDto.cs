namespace FoodOrdering.DTOs
{
    public class PlaceOrderDto
    {
        public List<CartItemDto> CartItems { get; set; } = new List<CartItemDto>();
        public decimal TotalAmount { get; set; }
    }
}
