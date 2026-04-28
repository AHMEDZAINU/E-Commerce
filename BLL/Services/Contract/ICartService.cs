namespace BLL.Services.Contract
{
    public interface ICartService
    {
        Task<Cart> GetCartByUserIdAsync(Guid userId);
        Task<List<CartItem>> GetCartItemsAsync(Guid userId);
        Task AddToCartAsync(Guid userId, Guid productId, int quantity); 
        Task RemoveFromCartAsync(Guid cartItemId);              
        Task ClearCartAsync(Guid userId);

    }
}
