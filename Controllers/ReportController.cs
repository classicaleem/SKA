using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SKA.Models;
using SKA.Repositories;
using System.Security.Claims;

namespace SKA.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IShopRepository _shopRepository;

        public ReportController(IOrderRepository orderRepository, IPaymentRepository paymentRepository, IShopRepository shopRepository)
        {
            _orderRepository = orderRepository;
            _paymentRepository = paymentRepository;
            _shopRepository = shopRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> DailySales(DateTime? fromDate = null, DateTime? toDate = null)
        {
            fromDate ??= DateTime.Today.AddDays(-30);
            toDate ??= DateTime.Today;

            var orders = await _orderRepository.GetByDateRangeAsync(fromDate.Value, toDate.Value);
            var salesData = orders.Where(o => o.Status == "Delivered")
                                 .GroupBy(o => o.OrderDate.Date)
                                 .Select(g => new
                                 {
                                     Date = g.Key,
                                     TotalSales = g.Sum(o => o.TotalAmount),
                                     OrderCount = g.Count()
                                 })
                                 .OrderBy(x => x.Date)
                                 .ToList();

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            return View(salesData);
        }

        public async Task<IActionResult> ShopWiseReport()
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

            var reportData = new List<dynamic>();

            foreach (var shop in shops)
            {
                var orders = await _orderRepository.GetByShopAsync(shop.ShopId);
                var payments = await _paymentRepository.GetByShopAsync(shop.ShopId);

                reportData.Add(new
                {
                    ShopName = shop.ShopName,
                    OwnerName = shop.OwnerName,
                    TotalOrders = orders.Count(),
                    TotalSales = orders.Where(o => o.Status == "Delivered").Sum(o => o.TotalAmount),
                    TotalPayments = payments.Sum(p => p.Amount),
                    OutstandingAmount = shop.CurrentBalance
                });
            }

            return View(reportData);
        }

        public async Task<IActionResult> PaymentReport(DateTime? fromDate = null, DateTime? toDate = null)
        {
            fromDate ??= DateTime.Today.AddDays(-30);
            toDate ??= DateTime.Today;

            var payments = await _paymentRepository.GetByDateRangeAsync(fromDate.Value, toDate.Value);
            var paymentData = payments.GroupBy(p => new { p.PaymentDate.Date, p.PaymentType })
                                    .Select(g => new
                                    {
                                        Date = g.Key.Date,
                                        PaymentType = g.Key.PaymentType,
                                        TotalAmount = g.Sum(p => p.Amount),
                                        TransactionCount = g.Count()
                                    })
                                    .OrderBy(x => x.Date)
                                    .ThenBy(x => x.PaymentType)
                                    .ToList();

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            return View(paymentData);
        }

        public async Task<IActionResult> OutstandingReport()
        {
            var shops = await _shopRepository.GetShopsWithOutstandingAsync();
            return View(shops);
        }
    }
}
