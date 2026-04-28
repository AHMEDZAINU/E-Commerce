using BLL.Services.Contract;
using DAL.Repositories.Contract;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceMVCClaude.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(IOrderService orderService, ICartService cartService)
        {
            _orderService = orderService;
            _cartService = cartService;
        }

        private Guid? GetUserId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return null;
            return Guid.Parse(userIdStr);
        }

        // GET: /Order/Checkout
        public async Task<IActionResult> Checkout()
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var cartItems = await _cartService.GetCartItemsAsync(userId.Value);
            if (!cartItems.Any())
            {
                TempData["Error"] = "السلة فاضية!";
                return RedirectToAction("Index", "Cart");
            }

            var viewModel = new CartVM
            {
                Items = cartItems.Select(ci => new CartItemVM
                {
                    CartItemId = ci.Id,
                    ProductName = ci.Product?.Name ?? "منتج غير معروف",
                    Price = ci.Product?.Price ?? 0,
                    Quantity = ci.Quantity
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: /Order/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder()
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            try
            {
                var order = await _orderService.CreateOrderAsync(userId.Value);
                TempData["Success"] = "تم تأكيد طلبك بنجاح! ✅";
                return RedirectToAction(nameof(OrderConfirmation), new { orderId = order.Id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Cart");
            }
        }

        // GET: /Order/OrderConfirmation
        public async Task<IActionResult> OrderConfirmation(Guid orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null) return NotFound();

            var allOrderItems = await _unitOfWork.OrderItems.GetAllAsync();
            var orderItems = allOrderItems.Where(oi => oi.OrderId == orderId).ToList();

            foreach (var item in orderItems)
                item.Product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);

            var viewModel = new OrderVM
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                Items = orderItems.Select(oi => new OrderItemViewModel
                {
                    ProductName = oi.Product?.Name ?? "منتج غير معروف",
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            };

            return View(viewModel);
        }

        // GET: /Order/MyOrders
        public async Task<IActionResult> MyOrders()
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var orders = await _orderService.GetOrdersByUserIdAsync(userId.Value);

            var viewModels = orders.Select(o => new OrderVM
            {
                Id = o.Id,
                TotalPrice = o.TotalPrice,
                Status = o.Status,
                CreatedAt = o.CreatedAt
            });

            return View(viewModels);
        }
    }
}
