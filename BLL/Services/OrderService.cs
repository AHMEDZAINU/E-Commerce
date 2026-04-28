using DAL.Repositories.Contract;

namespace BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICartService _cartService;

        public OrderService(IUnitOfWork unitOfWork, ICartService cartService)
        {
            _unitOfWork = unitOfWork;
            _cartService = cartService;
        }

        public async Task<Order> CreateOrderAsync(Guid userId)
        {
            // ✅ جيب الـ Cart Items
            var cartItems = await _cartService.GetCartItemsAsync(userId);
            if (!cartItems.Any())
                throw new Exception("السلة فاضية!");

            // ✅ احسب الـ Total
            decimal total = cartItems.Sum(ci => ci.Product.Price * ci.Quantity);

            // ✅ اعمل الـ Order
            var order = new Order
            {
                UserId = userId,
                TotalPrice = total,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveAsync();

            // ✅ اعمل OrderItems
            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                };
                await _unitOfWork.OrderItems.AddAsync(orderItem);

                // ✅ Business Rule: نقص الـ Stock
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                product.Stock -= item.Quantity;
                await _unitOfWork.Products.UpdateAsync(product);
            }

            await _unitOfWork.SaveAsync();

            // ✅ فرغ الـ Cart بعد الـ Order
            await _cartService.ClearCartAsync(userId);

            return order;
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(Guid userId)
        {
            var allOrders = await _unitOfWork.Orders.GetAllAsync();
            return allOrders.Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt);
        }

        public async Task<Order> GetOrderByIdAsync(Guid orderId)
        {
            return await _unitOfWork.Orders.GetByIdAsync(orderId);
        }

        public async Task UpdateOrderStatusAsync(Guid orderId, string status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null)
                throw new Exception("الأوردر مش موجود");

            order.Status = status;
            await _unitOfWork.Orders.UpdateAsync(order);
            await _unitOfWork.SaveAsync();
        }
    }
}
