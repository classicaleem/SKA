// Controllers/HomeController.cs - FIXED VERSION
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SKA.Models.ViewModels;
using SKA.Repositories;
using System.Security.Claims;

namespace SKA.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IShopRepository _shopRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;

        public HomeController(IShopRepository shopRepository, IOrderRepository orderRepository, IPaymentRepository paymentRepository)
        {
            _shopRepository = shopRepository;
            _orderRepository = orderRepository;
            _paymentRepository = paymentRepository;
        }

        public async Task<IActionResult> Index()
        {
            // Initialize empty dashboard model
            var viewModel = new DashboardViewModel
            {
                TotalShops = 0,
                ActiveOrders = 0,
                TodaysSales = 0,
                PendingPayments = 0,
                RecentOrders = new List<SKA.Models.Order>(),
                LowStockProducts = new List<SKA.Models.Inventory>()
            };

            try
            {
                // Check if user is authenticated
                if (!User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account");
                }

                var userRole = User.FindFirstValue(ClaimTypes.Role);
                var userIdClaim = User.FindFirstValue("UserId");

                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return RedirectToAction("Login", "Account");
                }

                if (userRole == "Admin")
                {
                    var allShops = await _shopRepository.GetAllAsync();
                    viewModel.TotalShops = allShops?.Count() ?? 0;

                    var pendingOrders = await _orderRepository.GetPendingOrdersAsync();
                    viewModel.ActiveOrders = pendingOrders?.Count() ?? 0;

                    var todaysOrders = await _orderRepository.GetByDateRangeAsync(DateTime.Today, DateTime.Today);
                    viewModel.TodaysSales = todaysOrders?.Where(o => o.Status == "Delivered").Sum(o => o.TotalAmount) ?? 0;

                    var outstandingShops = await _shopRepository.GetShopsWithOutstandingAsync();
                    viewModel.PendingPayments = outstandingShops?.Sum(s => s.CurrentBalance) ?? 0;

                    var recentOrders = await _orderRepository.GetAllAsync();
                    viewModel.RecentOrders = recentOrders?.Take(5).ToList() ?? new List<SKA.Models.Order>();
                }
                else if (userRole == "Salesman")
                {
                    var salesmanShops = await _shopRepository.GetBySalesmanAsync(userId);
                    viewModel.TotalShops = salesmanShops?.Count() ?? 0;

                    var salesmanOrders = new List<SKA.Models.Order>();
                    if (salesmanShops != null)
                    {
                        foreach (var shop in salesmanShops)
                        {
                            try
                            {
                                var shopOrders = await _orderRepository.GetByShopAsync(shop.ShopId);
                                if (shopOrders != null)
                                    salesmanOrders.AddRange(shopOrders);
                            }
                            catch
                            {
                                // Skip this shop if there's an error
                                continue;
                            }
                        }
                    }

                    viewModel.ActiveOrders = salesmanOrders.Count(o => o.Status == "Pending");
                    viewModel.TodaysSales = salesmanOrders.Where(o => o.OrderDate.Date == DateTime.Today && o.Status == "Delivered").Sum(o => o.TotalAmount);
                    viewModel.PendingPayments = salesmanShops?.Sum(s => s.CurrentBalance) ?? 0;

                    viewModel.RecentOrders = salesmanOrders.OrderByDescending(o => o.OrderDate).Take(5).ToList();
                }
            }
            catch (Exception ex)
            {
                // Log the exception if you have logging configured
                // For now, just use the empty viewModel
                ViewBag.Error = "Error loading dashboard data. Please try refreshing the page.";
            }

            return View(viewModel);
        }

    }
}