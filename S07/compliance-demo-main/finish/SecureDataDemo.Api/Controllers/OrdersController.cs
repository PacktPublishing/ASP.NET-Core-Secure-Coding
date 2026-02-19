using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureDataDemo.Api.Logging;
using SecureDataDemo.Api.Models;
using SecureDataDemo.Infrastructure.Data;
using SecureDataDemo.Infrastructure.Entities;
using SecureDataDemo.Infrastructure.Services;

namespace SecureDataDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(
    SecureDataDbContext context,
    ILogger<OrdersController> logger,
    IAuditLogger auditLogger) : ControllerBase
{

    /// <summary>
    /// Get a specific order by ID with payment details.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDetailDto>> GetOrder(int id)
    {
        var order = await context.Orders
            .Include(o => o.Customer)
            .Include(o => o.PaymentDetail)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            logger.LogWarning(LoggingEvents.OrderRetrieved,
                "Order not found: OrderId={OrderId}",
                id);
            return NotFound();
        }

        // ✅ SECURE: Application log with safe fields only (never log payment tokens)
        logger.LogInformation(LoggingEvents.OrderRetrieved,
            "Retrieved order: OrderId={OrderId}, OrderNumber={OrderNumber}, CustomerId={CustomerId}, TotalAmount={TotalAmount}",
            order.Id, order.OrderNumber, order.CustomerId, order.TotalAmount);

        // ✅ SECURE: Audit log with hashed sensitive fields
        await auditLogger.LogOrderActionAsync("RetrieveOrder", order);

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
                // CardToken is NEVER exposed in API response or logs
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
        // Generate correlation ID for distributed tracing
        var correlationId = Guid.NewGuid().ToString();

        // Verify customer exists
        var customer = await context.Customers.FindAsync(dto.CustomerId);
        if (customer == null)
        {
            logger.LogWarning(LoggingEvents.OrderCreated,
                "Order creation failed - customer not found: CustomerId={CustomerId}, CorrelationId={CorrelationId}",
                dto.CustomerId, correlationId);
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
            CardToken = dto.CardToken, // Encrypted by interceptor
            BillingEmail = dto.BillingEmail
        };

        context.Orders.Add(order);
        context.PaymentDetails.Add(paymentDetail);
        await context.SaveChangesAsync();

        // ✅ SECURE: Application logs with safe fields only
        logger.LogInformation(LoggingEvents.OrderCreated,
            "Created order: OrderId={OrderId}, OrderNumber={OrderNumber}, CustomerId={CustomerId}, TotalAmount={TotalAmount}, CorrelationId={CorrelationId}",
            order.Id, order.OrderNumber, order.CustomerId, order.TotalAmount, correlationId);

        logger.LogInformation(LoggingEvents.PaymentProcessed,
            "Stored payment detail: OrderId={OrderId}, CardLast4={CardLast4}, CorrelationId={CorrelationId}",
            order.Id, paymentDetail.CardNumberLast4, correlationId);

        // ✅ SECURE: Audit logs with hashed sensitive fields (token is hashed, never logged)
        await auditLogger.LogOrderActionAsync(nameof(LoggingEvents.OrderCreated), order);
        await auditLogger.LogPaymentActionAsync(nameof(LoggingEvents.PaymentProcessed), paymentDetail);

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