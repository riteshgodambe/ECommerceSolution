using Microsoft.AspNetCore.Mvc;
using ECommerceData.Models;

// AuthController.cs
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ECommerceDbContext _context;
    public AuthController(ECommerceDbContext context) => _context = context;

    [HttpPost("register")]
    public async Task<IActionResult> Register(User user)
    {
        if (user == null ||
        string.IsNullOrEmpty(user.Username) ||
        string.IsNullOrEmpty(user.Email) ||
        string.IsNullOrEmpty(user.Password))
        {
            return BadRequest("Invalid user data");
        }

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return Ok(user);
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] User login)
    {
        var user = _context.Users.FirstOrDefault(u => u.Username == login.Username && u.Password == login.Password);
        if (user == null) return Unauthorized();
        return Ok(user);
    }
}