namespace BLL.Services.Contract
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(Guid userId);
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(Guid userId);
        Task<Order> GetOrderByIdAsync(Guid orderId);
        Task UpdateOrderStatusAsync(Guid orderId, string status);

    }
}
