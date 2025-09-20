using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SKA.Models;
using SKA.Models.ViewModels;
using SKA.Repositories;
using System.Security.Claims;

namespace SKA.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IShopRepository _shopRepository;
        private readonly IOrderRepository _orderRepository;

        public PaymentController(IPaymentRepository paymentRepository, IShopRepository shopRepository, IOrderRepository orderRepository)
        {
            _paymentRepository = paymentRepository;
            _shopRepository = shopRepository;
            _orderRepository = orderRepository;
        }

        public async Task<IActionResult> Index()
        {
            var payments = await _paymentRepository.GetAllAsync();
            return View(payments);
        }

        public async Task<IActionResult> Details(int id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id);
            if (payment == null)
            {
                return NotFound();
            }
            return View(payment);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var userId = int.Parse(User.FindFirstValue("UserId"));

            var viewModel = new PaymentCreateViewModel();

            if (userRole == "Admin")
            {
                viewModel.Shops = (await _shopRepository.GetAllAsync()).ToList();
            }
            else // Salesman
            {
                viewModel.Shops = (await _shopRepository.GetBySalesmanAsync(userId)).ToList();
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirstValue("UserId"));

                var payment = new Payment
                {
                    ShopId = viewModel.ShopId,
                    OrderId = viewModel.OrderId,
                    Amount = viewModel.Amount,
                    PaymentDate = viewModel.PaymentDate,
                    PaymentType = viewModel.PaymentType,
                    ReferenceNumber = viewModel.ReferenceNumber,
                    CreatedBy = userId,
                    Remarks = viewModel.Remarks
                };

                await _paymentRepository.CreateAsync(payment);
                TempData["SuccessMessage"] = "Payment recorded successfully!";
                return RedirectToAction(nameof(Index));
            }

            // Reload dropdown data if validation fails
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var currentUserId = int.Parse(User.FindFirstValue("UserId"));

            if (userRole == "Admin")
            {
                viewModel.Shops = (await _shopRepository.GetAllAsync()).ToList();
            }
            else
            {
                viewModel.Shops = (await _shopRepository.GetBySalesmanAsync(currentUserId)).ToList();
            }

            return View(viewModel);
        }

        [HttpGet]
        public async Task<JsonResult> GetShopOrders(int shopId)
        {
            var orders = await _orderRepository.GetByShopAsync(shopId);
            var orderList = orders.Where(o => o.Status == "Delivered")
                                 .Select(o => new { value = o.OrderId, text = $"Order #{o.OrderId} - {o.OrderDate:dd/MM/yyyy} - ₹{o.TotalAmount}" })
                                 .ToList();
            return Json(orderList);
        }

        public async Task<IActionResult> ByShop(int shopId)
        {
            var payments = await _paymentRepository.GetByShopAsync(shopId);
            var shop = await _shopRepository.GetByIdAsync(shopId);
            ViewBag.ShopName = shop?.ShopName;
            return View(payments);
        }
    }
}
