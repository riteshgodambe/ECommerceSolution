using Microsoft.AspNetCore.Mvc;
using ECommerceData.Models;

// PaymentController.cs
[ApiController]
[Route("api/payments")]
public class PaymentController: ControllerBase 
{
  private readonly ECommerceDbContext _context;

  public PaymentController(ECommerceDbContext context)
  {
        _context = context;
  }

  [HttpPost]
  public async Task < IActionResult > MakePayment(Payment payment) 
  {
    payment.PaymentDate = DateTime.UtcNow;

    _context.Payments.Add(payment);

    var order = await _context.Orders.FindAsync(payment.OrderId);
    if (order == null) {
      return NotFound("Order with ID {payment.OrderId} not found.");
    }

    order.IsPaid = true;

    await _context.SaveChangesAsync();
    return Ok(payment);
  }
}