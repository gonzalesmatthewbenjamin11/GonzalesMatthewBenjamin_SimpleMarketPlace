using CODmarketplace.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CODmarketplace.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly INotificationService _notifications;
        private readonly IMarketService _market;

        public NotificationsController(INotificationService notifications, IMarketService market)
        {
            _notifications = notifications;
            _market = market;
        }

        // GET: /Notifications
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Include related Transaction + Item in the service so the view has context
            var items = await _notifications.ListAsync(userId);
            return View(items);
        }

        // POST: /Notifications/MarkRead/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _notifications.MarkReadAsync(id, userId);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Notifications/Remove/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _notifications.RemoveAsync(id, userId);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Notifications/ClearAll
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearAll()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _notifications.ClearAllAsync(userId);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Notifications/SellerRespond
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SellerRespond(int transactionId, bool isAvailable)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _market.SellerRespondAsync(transactionId, userId, isAvailable);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Notifications/ProvideAddress
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProvideAddress(int transactionId, string address)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _market.ProvideAddressAsync(transactionId, userId, address);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Notifications/SellerAccept
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SellerAccept(int transactionId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _market.SellerAcceptAsync(transactionId, userId);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Notifications/BuyerCancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuyerCancel(int transactionId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _market.BuyerCancelAsync(transactionId, userId);
            return RedirectToAction(nameof(Index));
        }
    }
}
