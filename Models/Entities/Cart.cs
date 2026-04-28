namespace Models.Entities
{
    public class Cart
    {
        public Guid Id { get; set; }

        // Foreign Key
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        // Navigation Properties
        public ApplicationUser User { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
    }
}