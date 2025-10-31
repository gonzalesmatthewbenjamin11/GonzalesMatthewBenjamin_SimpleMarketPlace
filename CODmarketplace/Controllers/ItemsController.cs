// Controllers/ItemsController.cs
using CODmarketplace.Services.Interfaces;
using CODmarketplace.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CODmarketplace.Controllers
{
    [Authorize] // Require login for all actions unless explicitly allowed
    public class ItemsController : Controller
    {
        private readonly IMarketService _market;
        private readonly IWebHostEnvironment _env;

        public ItemsController(IMarketService market, IWebHostEnvironment env)
        {
            _market = market;
            _env = env;
        }

        // GET: /Items/Index
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var items = await _market.GetAllItemsAsync();
            return View(items);
        }

        // GET: /Items/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var item = await _market.GetItemAsync(id);
            if (item == null) return NotFound();

            bool isOwner = false;
            if (User.Identity?.IsAuthenticated == true)
            {
                var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                isOwner = (item.SellerId == currentUserId);
            }

            ViewBag.IsOwner = isOwner;
            return View(item);
        }

        // GET: /Items/Create
        public IActionResult Create() => View(new ItemCreateViewModel());

        // POST: /Items/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemCreateViewModel vm, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(vm);

            var sellerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            string? imagePath = null;
            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsDir))
                    Directory.CreateDirectory(uploadsDir);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                imagePath = "/uploads/" + fileName;
            }

            await _market.CreateItemAsync(sellerId, vm.Title, vm.Description, vm.Price, imagePath);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Items/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _market.GetItemAsync(id);
            if (item == null) return NotFound();

            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (item.SellerId != currentUserId) return Unauthorized();

            var vm = new ItemCreateViewModel
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                Price = item.Price,
                ImageUrl = item.ImageUrl
            };

            return View(vm);
        }

        // POST: /Items/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ItemCreateViewModel vm, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(vm);

            var item = await _market.GetItemAsync(vm.Id);
            if (item == null) return NotFound();

            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (item.SellerId != currentUserId) return Unauthorized();

            string? imagePath = item.ImageUrl; // keep old image
            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsDir))
                    Directory.CreateDirectory(uploadsDir);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                imagePath = "/uploads/" + fileName;
            }

            // Update fields
            item.Title = vm.Title;
            item.Description = vm.Description;
            item.Price = vm.Price;
            item.ImageUrl = imagePath;

            await _market.UpdateItemAsync(item);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Items/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _market.GetItemAsync(id);
            if (item == null) return NotFound();

            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (item.SellerId != currentUserId) return Unauthorized();

            await _market.DeleteItemAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: /Items/MarkAsSold/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsSold(int id)
        {
            var item = await _market.GetItemAsync(id);
            if (item == null) return NotFound();

            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (item.SellerId != currentUserId) return Unauthorized();

            await _market.MarkAsSoldAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
