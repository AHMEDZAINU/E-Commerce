using DAL.Repositories.Contract;

namespace BLL.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Cart> GetCartByUserIdAsync(Guid userId)
        {
            var carts = await _unitOfWork.Carts.GetAllAsync();
            return carts.FirstOrDefault(c => c.UserId == userId);
        }

        public async Task<List<CartItem>> GetCartItemsAsync(Guid userId)
        {
            var cart = await GetCartByUserIdAsync(userId);
            if (cart == null) return new List<CartItem>();

            var allItems = await _unitOfWork.CartItems.GetAllAsync();
            var allProducts = await _unitOfWork.Products.GetAllAsync();

            // ربط الـ Product بالـ CartItem
            var cartItems = allItems
                .Where(ci => ci.CartId == cart.Id)
                .ToList();

            foreach (var item in cartItems)
                item.Product = allProducts.FirstOrDefault(p => p.Id == item.ProductId);

            return cartItems;
        }

        public async Task AddToCartAsync(Guid userId, Guid productId, int quantity)
        {
            // ✅ Business Rule: تأكد إن الـ Product موجود وعنده Stock
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null || product.Stock < quantity)
                throw new Exception("المنتج غير متاح أو الكمية غير كافية");

            // جيب الـ Cart أو اعمل واحدة جديدة
            var cart = await GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await _unitOfWork.Carts.AddAsync(cart);
                await _unitOfWork.SaveAsync();
            }

            // لو المنتج موجود في الـ Cart زود الكمية بس
            var allItems = await _unitOfWork.CartItems.GetAllAsync();
            var existingItem = allItems
                .FirstOrDefault(ci => ci.CartId == cart.Id && ci.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                await _unitOfWork.CartItems.UpdateAsync(existingItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity
                };
                await _unitOfWork.CartItems.AddAsync(cartItem);
            }

            await _unitOfWork.SaveAsync();
        }

        public async Task RemoveFromCartAsync(Guid cartItemId)
        {
            await _unitOfWork.CartItems.DeleteAsync(cartItemId);
            await _unitOfWork.SaveAsync();
        }

        public async Task ClearCartAsync(Guid userId)
        {
            var cart = await GetCartByUserIdAsync(userId);
            if (cart == null) return;

            var allItems = await _unitOfWork.CartItems.GetAllAsync();
            var cartItems = allItems.Where(ci => ci.CartId == cart.Id);

            foreach (var item in cartItems)
                await _unitOfWork.CartItems.DeleteAsync(item.Id);

            await _unitOfWork.SaveAsync();
        }

    }
}
