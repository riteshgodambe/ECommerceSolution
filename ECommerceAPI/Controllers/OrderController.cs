using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceData.Models;
using Microsoft.Extensions.Logging;

// OrderController.cs
[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly ECommerceDbContext _context;
    private readonly ILogger<OrderController> _logger;

    // public OrderController(ECommerceDbContext context)
    // {
    //     _context = context;
    // }

    public OrderController(ECommerceDbContext context, ILogger<OrderController> logger)
    {
        _context = context;
        _logger = logger;
    }


    [HttpPost("place")]
    public async Task < IActionResult > PlaceOrder(Order order) 
    {
         _logger.LogInformation("Received order request for UserId: {UserId}", order.UserId);

        order.OrderDate = DateTime.UtcNow;
        order.IsPaid = false;
        try 
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order saved successfully with ID: {OrderId}", order.Id);

            return Ok(order);
        }
        catch(Exception ex) 
        {
             _logger.LogError(ex, "Error occurred while placing order");
             
            return StatusCode(500, ex.Message); // 🔥 returns real error
        }
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetOrders(int userId)
    {
        var orders = await _context.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .ToListAsync();

        return Ok(orders);
    }
}