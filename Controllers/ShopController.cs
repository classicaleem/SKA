using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SKA.Models;
using SKA.Repositories;
using System.Security.Claims;

namespace SKA.Controllers
{
    [Authorize]
    public class ShopController : Controller
    {
        private readonly IShopRepository _shopRepository;
        private readonly IUserRepository _userRepository;

        public ShopController(IShopRepository shopRepository, IUserRepository userRepository)
        {
            _shopRepository = shopRepository;
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index()
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var userId = int.Parse(User.FindFirstValue("UserId"));

            IEnumerable<Shop> shops;

            if (userRole == "Admin")
            {
                shops = await _shopRepository.GetAllAsync();
            }
            else // Salesman
            {
                shops = await _shopRepository.GetBySalesmanAsync(userId);
            }

            return View(shops);
        }

        public async Task<IActionResult> Details(int id)
        {
            var shop = await _shopRepository.GetByIdAsync(id);
            if (shop == null)
            {
                return NotFound();
            }

            // Check if user has access to this shop
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var userId = int.Parse(User.FindFirstValue("UserId"));

            if (userRole == "Salesman" && shop.SalesmanId != userId)
            {
                return Forbid();
            }

            return View(shop);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Salesmen = await _userRepository.GetByRoleAsync("Salesman");
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Shop shop)
        {
            if (ModelState.IsValid)
            {
                await _shopRepository.CreateAsync(shop);
                TempData["SuccessMessage"] = "Shop created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Salesmen = await _userRepository.GetByRoleAsync("Salesman");
            return View(shop);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var shop = await _shopRepository.GetByIdAsync(id);
            if (shop == null)
            {
                return NotFound();
            }

            ViewBag.Salesmen = await _userRepository.GetByRoleAsync("Salesman");
            return View(shop);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Shop shop)
        {
            if (ModelState.IsValid)
            {
                await _shopRepository.UpdateAsync(shop);
                TempData["SuccessMessage"] = "Shop updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Salesmen = await _userRepository.GetByRoleAsync("Salesman");
            return View(shop);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _shopRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Shop deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Outstanding()
        {
            var shops = await _shopRepository.GetShopsWithOutstandingAsync();
            return View(shops);
        }
    }
}