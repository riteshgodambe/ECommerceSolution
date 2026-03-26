using Microsoft.AspNetCore.Mvc;
using ECommerceData.Models;
using ECommerceWebApp.Services;

public class OrderController : Controller
{
    private readonly ApiService _apiService;

    public OrderController(ApiService apiService) => _apiService = apiService;

    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult PlaceOrder()
    {
        var products = new List<Product> {
            new Product{ Id=1, Name="Laptop", Price=50000 },
            new Product{ Id=2, Name="Mobile Phone", Price=15000 }
        };
        return View(products);
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder(int productId, int quantity)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var order = new Order
        {
            UserId = userId.Value,
            OrderDate = DateTime.UtcNow,
            OrderItems = new List<OrderItem> { new OrderItem { ProductId = productId, Quantity = quantity } },
            IsPaid = false
        };

        var createdOrder = await _apiService.PlaceOrder(order);
        return RedirectToAction("Payment", new { orderId = createdOrder.Id });
    }

    [HttpGet]
    public IActionResult Payment(int orderId)
    {
        ViewBag.OrderId = orderId;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Payment(Payment payment)
    {
        payment.PaymentDate = DateTime.UtcNow;

        await _apiService.MakePayment(payment);
        return RedirectToAction("Success");
    }

    public IActionResult Success() => View();
}