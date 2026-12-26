namespace FoodOrdering.DTOs
{
    public class CartItemDto
    {
        public int Fid { get; set; }
        public int Quantity { get; set; }

        // The Postman example in the PDF also uses Qty.
        public int? Qty { get; set; }
    }
}
