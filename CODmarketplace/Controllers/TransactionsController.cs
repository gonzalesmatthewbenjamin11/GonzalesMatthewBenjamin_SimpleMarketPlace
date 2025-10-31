// Controllers/TransactionsController.cs
using CODmarketplace.Services.Interfaces;
using CODmarketplace.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CODmarketplace.Controllers
{
    // Manages the button-driven COD flow
    [Authorize] // all actions here require login
    public class TransactionsController : Controller
    {
        private readonly IMarketService _market;
        public TransactionsController(IMarketService market) => _market = market;

        // Buyer clicks "Is this still available?"
        [HttpPost]
        public async Task<IActionResult> Interest(int itemId)
        {
            var buyerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var tx = await _market.MarkInterestAsync(itemId, buyerId);
            if (tx == null) return BadRequest("Unable to create interest.");

            // Redirect to notifications so buyer sees next steps
            return RedirectToAction("Index", "Notifications");
        }

        // Seller responds Yes/No
        [HttpPost]
        public async Task<IActionResult> SellerRespond(int transactionId, bool isAvailable)
        {
            var sellerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var tx = await _market.SellerRespondAsync(transactionId, sellerId, isAvailable);
            if (tx == null) return BadRequest("Invalid transaction or permission.");

            // Seller goes to notifications to track
            return RedirectToAction("Index", "Notifications");
        }

        // Buyer provides address after seller said Yes
        [HttpGet]
        public IActionResult ProvideAddress(int transactionId)
        {
            return View(new AddressViewModel { TransactionId = transactionId });
        }

        [HttpPost]
        public async Task<IActionResult> ProvideAddress(AddressViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var buyerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var tx = await _market.ProvideAddressAsync(vm.TransactionId, buyerId, vm.Address);
            if (tx == null) return BadRequest("Unable to provide address.");

            return RedirectToAction("Index", "Notifications");
        }

        // Seller accepts COD after address
        [HttpPost]
        public async Task<IActionResult> SellerAccept(int transactionId)
        {
            var sellerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var tx = await _market.SellerAcceptAsync(transactionId, sellerId);
            if (tx == null) return BadRequest("Unable to accept.");

            return RedirectToAction("Index", "Notifications");
        }

        // Buyer cancels
        [HttpPost]
        public async Task<IActionResult> BuyerCancel(int transactionId)
        {
            var buyerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var tx = await _market.BuyerCancelAsync(transactionId, buyerId);
            if (tx == null) return BadRequest("Unable to cancel at this stage.");

            return RedirectToAction("Index", "Notifications");
        }
    }
}
