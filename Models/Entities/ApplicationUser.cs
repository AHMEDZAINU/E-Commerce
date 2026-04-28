namespace Models.Entities
{
    public class ApplicationUser
    {
        public Guid Id { get; set; }
        public string Name { get; set; } 
        public string Email { get; set; }
        public string PasswordHash { get; set; } 
        public string Role { get; set; } = "Customer"; // Customer or Admin
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public ICollection<Order> Orders { get; set; }
        public Cart Cart { get; set; }
    }
}
