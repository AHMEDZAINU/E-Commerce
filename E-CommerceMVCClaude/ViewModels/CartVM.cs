namespace E_CommerceMVCClaude.ViewModels
{
    public class CartItemVM
    {
        public Guid CartItemId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Price * Quantity;
    }

    public class CartVM
    {
        public List<CartItemVM> Items { get; set; } = new();
        public decimal GrandTotal => Items.Sum(i => i.Total);
    }
}
