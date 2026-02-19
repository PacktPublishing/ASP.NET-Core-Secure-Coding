using InsecureShop.API.Data;
using InsecureShop.API.Models;
using InsecureShop.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsecureShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ShopDbContext _context;
    private readonly IAuthenticationService _authService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(ShopDbContext context, IAuthenticationService authService, ILogger<OrdersController> logger)
    {
        _context = context;
        _authService = authService;
        _logger = logger;
    }

    [HttpGet]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // Anyone can view all orders without authentication
    public IActionResult GetAllOrders()
    {
        var orders = _context.Orders.Include(o => o.Items).ToList();
        
        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogInformation($"Retrieved {orders.Count} orders");

        return Ok(orders);
    }

    [HttpGet("{id}")]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // VULNERABILITY: Broken access control - user can access any order
    public IActionResult GetOrderById(int id)
    {
        // VULNERABILITY: No input validation – OWASP A03
        var order = _context.Orders
            .Include(o => o.Items)
            .Include(o => o.User)
            .FirstOrDefault(o => o.Id == id);

        if (order == null)
            return NotFound();

        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogInformation($"Order {id} retrieved for user {order.User.Username} with total: {order.TotalAmount}");

        return Ok(order);
    }

    [HttpPost]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // VULNERABILITY: No authentication required to create orders
    public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
    {
        // VULNERABILITY: No input validation – OWASP A03
        // VULNERABILITY: Possible SQL Injection – OWASP A03
        var userQuery = $"SELECT * FROM Users WHERE Id = {request.UserId}";
        var user = _context.Users.FromSqlRaw(userQuery).FirstOrDefault();

        if (user == null)
            return BadRequest("User not found");

        var order = new Order
        {
            UserId = request.UserId,
            TotalAmount = 0,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        // Add order items
        decimal total = 0;
        foreach (var item in request.Items)
        {
            // VULNERABILITY: Possible SQL Injection – OWASP A03
            var productQuery = $"SELECT * FROM Products WHERE Id = {item.ProductId}";
            var product = _context.Products.FromSqlRaw(productQuery).FirstOrDefault();

            if (product == null)
                continue;

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            };

            _context.OrderItems.Add(orderItem);
            total += product.Price * item.Quantity;
        }

        order.TotalAmount = total;
        _context.SaveChanges();

        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogWarning($"Order created for user ID {request.UserId} with total amount: {total}");

        return Ok(new { orderId = order.Id, message = "Order created", total = total });
    }

    [HttpPut("{id}/status")]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // Anyone can update order status without authentication
    public IActionResult UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        // VULNERABILITY: No input validation – OWASP A03
        var order = _context.Orders.FirstOrDefault(o => o.Id == id);

        if (order == null)
            return NotFound();

        order.Status = request.Status;
        _context.SaveChanges();

        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogWarning($"Order {id} status updated to: {request.Status}");

        return Ok(new { message = "Order status updated" });
    }

    [HttpDelete("{id}")]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // Anyone can delete any order
    public IActionResult DeleteOrder(int id)
    {
        var order = _context.Orders.Include(o => o.Items).FirstOrDefault(o => o.Id == id);

        if (order == null)
            return NotFound();

        _context.OrderItems.RemoveRange(order.Items);
        _context.Orders.Remove(order);
        _context.SaveChanges();

        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogWarning($"Order {id} deleted by unauthorized user");

        return Ok(new { message = "Order deleted" });
    }

    [HttpGet("user/{userId}")]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // VULNERABILITY: Broken access control - user can access any user's orders
    public IActionResult GetUserOrders(int userId)
    {
        // VULNERABILITY: Possible SQL Injection – OWASP A03
        var query = $"SELECT * FROM Orders WHERE UserId = {userId}";
        var orders = _context.Orders.FromSqlRaw(query).Include(o => o.Items).ToList();

        if (!orders.Any())
            return NotFound("No orders found");

        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogWarning($"Orders retrieved for user {userId}");

        return Ok(orders);
    }
}

public class CreateOrderRequest
{
    public int UserId { get; set; }
    public List<OrderItemInput> Items { get; set; } = new List<OrderItemInput>();
}

public class OrderItemInput
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
