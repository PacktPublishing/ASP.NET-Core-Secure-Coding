using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureDataDemo.Api.Models;
using SecureDataDemo.Infrastructure.Data;
using SecureDataDemo.Infrastructure.Entities;

namespace SecureDataDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly SecureDataDbContext _context;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(SecureDataDbContext context, ILogger<OrdersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get a specific order by ID with payment details.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDetailDto>> GetOrder(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.PaymentDetail)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        // TODO: SECURITY RISK - This logs the entire order including payment details!
        // We will fix this in the Secure Logging lecture by masking sensitive data.
        _logger.LogInformation("Retrieved order: {@Order}", order);

        var dto = new OrderDetailDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            TotalAmount = order.TotalAmount,
            Notes = order.Notes,
            CreatedOn = order.CreatedOn,
            Customer = new CustomerSummaryDto
            {
                Id = order.Customer.Id,
                FullName = order.Customer.FullName,
                Email = order.Customer.Email
            },
            PaymentDetail = order.PaymentDetail == null ? null : new PaymentDetailDto
            {
                CardHolderName = order.PaymentDetail.CardHolderName,
                CardNumberLast4 = order.PaymentDetail.CardNumberLast4,
                BillingEmail = order.PaymentDetail.BillingEmail
                // Note: Not exposing CardToken in API response (good practice)
            }
        };

        return Ok(dto);
    }

    /// <summary>
    /// Create a new order with payment information.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<OrderDetailDto>> CreateOrder(CreateOrderDto dto)
    {
        // Verify customer exists
        var customer = await _context.Customers.FindAsync(dto.CustomerId);
        if (customer == null)
        {
            return BadRequest("Customer not found");
        }

        var order = new Order
        {
            CustomerId = dto.CustomerId,
            OrderNumber = dto.OrderNumber,
            TotalAmount = dto.TotalAmount,
            Notes = dto.Notes,
            CreatedOn = DateTime.UtcNow
        };

        var paymentDetail = new PaymentDetail
        {
            Order = order,
            CardHolderName = dto.CardHolderName,
            CardNumberLast4 = dto.CardNumberLast4,
            CardToken = dto.CardToken, // TODO: CRITICAL - Encrypt this before storing!
            BillingEmail = dto.BillingEmail
        };

        _context.Orders.Add(order);
        _context.PaymentDetails.Add(paymentDetail);
        await _context.SaveChangesAsync();

        // TODO: MAJOR SECURITY ISSUE - This log includes payment token in plaintext!
        // We will demonstrate the problem in lectures and fix it.
        _logger.LogInformation("Created order {@Order} with payment {@Payment}", order, paymentDetail);

        // TODO: Create audit log entry
        // This will be implemented when we add IAuditLogger service

        var result = new OrderDetailDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            TotalAmount = order.TotalAmount,
            Notes = order.Notes,
            CreatedOn = order.CreatedOn,
            Customer = new CustomerSummaryDto
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email
            },
            PaymentDetail = new PaymentDetailDto
            {
                CardHolderName = paymentDetail.CardHolderName,
                CardNumberLast4 = paymentDetail.CardNumberLast4,
                BillingEmail = paymentDetail.BillingEmail
            }
        };

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, result);
    }
}
