using BLL.Services.Contract;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceMVCClaude.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // ✅ Helper: جيب الـ UserId من الـ Session
        private Guid? GetUserId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return null;
            return Guid.Parse(userIdStr);
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var cartItems = await _cartService.GetCartItemsAsync(userId.Value);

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

        // POST: /Cart/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(Guid productId, int quantity = 1)
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            try
            {
                await _cartService.AddToCartAsync(userId.Value, productId, quantity);
                TempData["Success"] = "تم إضافة المنتج للسلة ✅";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index", "Product");
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(Guid cartItemId)
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            await _cartService.RemoveFromCartAsync(cartItemId);
            TempData["Success"] = "تم حذف المنتج من السلة";

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            await _cartService.ClearCartAsync(userId.Value);
            TempData["Success"] = "تم تفريغ السلة";

            return RedirectToAction(nameof(Index));
        }
    }
}
