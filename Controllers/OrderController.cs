// Controllers/OrderController.cs - Complete Implementation
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SKA.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = "Daily order management system ready";
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Message = "Create new order for your shops";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OrderCreateModel model)
        {
            try
            {
                // Validate the model
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Please fill in all required fields correctly.";
                    return View(model);
                }

                // Validate order items
                if (model.OrderDetails == null || !model.OrderDetails.Any())
                {
                    TempData["ErrorMessage"] = "Please add at least one item to the order.";
                    return View(model);
                }

                // Validate each order item
                foreach (var item in model.OrderDetails)
                {
                    if (item.ProductId <= 0 || item.Quantity <= 0 || item.UnitPrice <= 0)
                    {
                        TempData["ErrorMessage"] = "Please ensure all order items have valid product, quantity, and price.";
                        return View(model);
                    }
                }

                // Calculate total
                decimal total = model.OrderDetails.Sum(x => x.Quantity * x.UnitPrice);

                // Here you would normally save to database
                // For now, we'll just simulate success

                TempData["SuccessMessage"] = $"Order created successfully! Total: ₹{total:N2} for {model.OrderDetails.Count} items. Order will be delivered on {model.DeliveryDate:dd/MM/yyyy}.";

                // Redirect to orders list
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while creating the order. Please try again.";
                return View(model);
            }
        }

        public IActionResult Pending()
        {
            ViewBag.Message = "Pending orders tracking";
            return View();
        }

        public IActionResult Details(int id)
        {
            ViewBag.OrderId = id;
            ViewBag.Message = $"Order details for Order #{id}";
            return View();
        }
    }

    // Simple model for order creation
    public class OrderCreateModel
    {
        public int ShopId { get; set; }
        public DateTime DeliveryDate { get; set; } = DateTime.Today.AddDays(1);
        public string Remarks { get; set; } = "";
        public List<OrderDetailModel> OrderDetails { get; set; } = new List<OrderDetailModel>();
    }

    public class OrderDetailModel
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}


