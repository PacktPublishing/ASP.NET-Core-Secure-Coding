using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureDataDemo.Api.Logging;
using SecureDataDemo.Api.Models;
using SecureDataDemo.Infrastructure.Data;
using SecureDataDemo.Infrastructure.Entities;
using SecureDataDemo.Infrastructure.Helpers;
using SecureDataDemo.Infrastructure.Services;

namespace SecureDataDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(
    SecureDataDbContext context,
    ILogger<CustomersController> logger,
    IAuditLogger auditLogger) : ControllerBase
{

    /// <summary>
    /// Get all customers with their order count.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerListDto>>> GetCustomers()
    {
        var customers = await context.Customers
            .Include(c => c.Orders)
            .Where(c => !c.IsAnonymized)
            .Select(c => new CustomerListDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                City = c.City,
                Country = c.Country,
                OrdersCount = c.Orders.Count
            })
            .ToListAsync();

        logger.LogInformation(LoggingEvents.CustomerRetrieved,
            "Retrieved customer list with {Count} customers",
            customers.Count);

        return Ok(customers);
    }

    /// <summary>
    /// Get a specific customer by ID with all orders.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDetailDto>> GetCustomer(int id)
    {
        var customer = await context.Customers
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
        {
            logger.LogWarning(LoggingEvents.CustomerRetrieved,
                "Customer not found: CustomerId={CustomerId}",
                id);
            return NotFound();
        }

        // ✅ SECURE: Application log with safe fields only
        logger.LogInformation(LoggingEvents.CustomerRetrieved,
            "Retrieved customer details: CustomerId={CustomerId}, City={City}, Country={Country}",
            customer.Id, customer.City, customer.Country);

        // ✅ SECURE: Audit log with hashed sensitive fields
        await auditLogger.LogCustomerActionAsync("RetrieveCustomer", customer);

        var dto = new CustomerDetailDto
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber,
            NationalId = SensitiveDataMaskingHelper.MaskSensitiveData(customer.NationalId),
            AddressLine1 = customer.AddressLine1,
            City = customer.City,
            Country = customer.Country,
            CreatedOn = customer.CreatedOn,
            Orders = customer.Orders.Select(o => new OrderSummaryDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                TotalAmount = o.TotalAmount,
                CreatedOn = o.CreatedOn
            }).ToList()
        };

        return Ok(dto);
    }

    /// <summary>
    /// Create a new customer.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CustomerDetailDto>> CreateCustomer(CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            NationalId = dto.NationalId, // Encrypted by interceptor
            AddressLine1 = dto.AddressLine1,
            City = dto.City,
            Country = dto.Country,
            CreatedOn = DateTime.UtcNow,
            LastUpdatedOn = DateTime.UtcNow,
            IsAnonymized = false
        };

        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        // ✅ SECURE: Application log with safe fields only
        logger.LogInformation(LoggingEvents.CustomerCreated,
            "Created new customer: CustomerId={CustomerId}, City={City}, Country={Country}",
            customer.Id, customer.City, customer.Country);

        // ✅ SECURE: Audit log with hashed sensitive fields for tamper detection
        await auditLogger.LogCustomerActionAsync(nameof(LoggingEvents.CustomerCreated), customer);

        var result = new CustomerDetailDto
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber,
            NationalId = customer.NationalId,
            AddressLine1 = customer.AddressLine1,
            City = customer.City,
            Country = customer.Country,
            CreatedOn = customer.CreatedOn,
            Orders = new List<OrderSummaryDto>()
        };

        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, result);
    }
}