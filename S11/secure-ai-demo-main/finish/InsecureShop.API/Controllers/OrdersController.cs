using InsecureShop.API.Data;
using InsecureShop.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace InsecureShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ShopDbContext _context;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(ShopDbContext context, ILogger<OrdersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [Authorize(Policy = "RequireUser")]
    [HttpGet]
    public IActionResult GetAllOrders()
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
            return Unauthorized();

        var orders = _context.Orders
            .Where(o => o.UserId == int.Parse(currentUserId))
            .Include(o => o.Items)
            .ToList();
        
        _logger.LogInformation("Orders listed: count={Count}, requester={Requester}", orders.Count, GetRequester());

        return Ok(orders);
    }

    [Authorize(Policy = "RequireUser")]
    [HttpGet("{id}")]
    public IActionResult GetOrderById(int id)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
            return Unauthorized();

        var order = _context.Orders
            .Include(o => o.Items)
            .Include(o => o.User)
            .FirstOrDefault(o => o.Id == id && o.UserId == int.Parse(currentUserId));

        if (order == null)
            return NotFound();

        _logger.LogInformation("Order retrieved: orderId={OrderId}, requester={Requester}", id, GetRequester());

        return Ok(order);
    }

    [Authorize(Policy = "RequireUser")]
    [HttpPost]
    public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = _context.Users.FirstOrDefault(u => u.Id == request.UserId);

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
            var product = _context.Products.FirstOrDefault(p => p.Id == item.ProductId);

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

        _logger.LogInformation("Order created: orderId={OrderId}, itemCount={ItemCount}, requester={Requester}", order.Id, request.Items.Count, GetRequester());

        return Ok(new { orderId = order.Id, message = "Order created", total = total });
    }

    [Authorize(Policy = "RequireUser")]
    [HttpPut("{id}/status")]
    public IActionResult UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
            return Unauthorized();

        var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.UserId == int.Parse(currentUserId));

        if (order == null)
            return NotFound();
        order.Status = request.Status;
        _context.SaveChanges();

        _logger.LogInformation("Order status updated: orderId={OrderId}, newStatus={Status}, requester={Requester}", id, request.Status, GetRequester());

        return Ok(new { message = "Order status updated" });
    }

    [Authorize(Policy = "RequireUser")]
    [HttpDelete("{id}")]
    public IActionResult DeleteOrder(int id)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
            return Unauthorized();

        var order = _context.Orders
            .Include(o => o.Items)
            .FirstOrDefault(o => o.Id == id && o.UserId == int.Parse(currentUserId));

        if (order == null)
            return NotFound();

        _context.OrderItems.RemoveRange(order.Items);
        _context.Orders.Remove(order);
        _context.SaveChanges();

        _logger.LogInformation("Order deleted: orderId={OrderId}, requester={Requester}", id, GetRequester());

        return Ok(new { message = "Order deleted" });
    }

    [Authorize(Policy = "RequireUser")]
    [HttpGet("user/{userId}")]
    public IActionResult GetUserOrders(int userId)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId == null)
            return Unauthorized();

        var parsedCurrentUserId = int.TryParse(currentUserId, out var id) ? id : -1;
        if (parsedCurrentUserId != userId)
            return Forbid();

        var orders = _context.Orders.Where(o => o.UserId == userId).Include(o => o.Items).ToList();

        if (!orders.Any())
            return NotFound("No orders found");

        _logger.LogInformation("Orders listed for userId={UserId}, count={Count}, requester={Requester}", userId, orders.Count, GetRequester());

        return Ok(orders);
    }

    private string GetRequester()
    {
        return User?.Identity?.Name
            ?? User?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? "unknown";
    }
}

public class CreateOrderRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "UserId must be a valid positive integer")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Items list is required")]
    [MinLength(1, ErrorMessage = "At least one item is required")]
    public List<OrderItemInput> Items { get; set; } = new List<OrderItemInput>();
}

public class OrderItemInput
{
    [Range(1, int.MaxValue, ErrorMessage = "ProductId must be a valid positive integer")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int Quantity { get; set; }
}

public class UpdateOrderStatusRequest
{
    [Required(ErrorMessage = "Status is required")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Status must be 1-50 characters")]
    public string Status { get; set; } = string.Empty;
}
