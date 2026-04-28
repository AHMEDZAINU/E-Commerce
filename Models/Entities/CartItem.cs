namespace Models.Entities
{
    public class CartItem
    {
        public Guid Id { get; set; }
        public int Quantity { get; set; }

        // Foreign Keys
        [ForeignKey("Cart")]
        public Guid CartId { get; set; }
        [ForeignKey("Product")]
        public Guid ProductId { get; set; }

        // Navigation Properties
        public Cart Cart { get; set; }
        public Product Product { get; set; }
    }
}