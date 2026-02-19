using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureDataDemo.Api.Models;
using SecureDataDemo.Infrastructure.Data;
using SecureDataDemo.Infrastructure.Entities;

namespace SecureDataDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly SecureDataDbContext _context;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(SecureDataDbContext context, ILogger<CustomersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all customers with their order count.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerListDto>>> GetCustomers()
    {
        var customers = await _context.Customers
            .Include(c => c.Orders)
            .Where(c => !c.IsAnonymized) // Don't show anonymized customers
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

        return Ok(customers);
    }

    /// <summary>
    /// Get a specific customer by ID with all orders.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDetailDto>> GetCustomer(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
        {
            return NotFound();
        }

        // TODO: This log currently includes PII and possibly payment details.
        // In the Secure Logging lecture we will remove or mask sensitive fields.
        // SECURITY CONCERN: Logging entire customer object with PII!
        _logger.LogInformation("Retrieved customer details: {@Customer}", customer);

        var dto = new CustomerDetailDto
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber,
            NationalId = customer.NationalId, // TODO: Should this be masked?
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
            NationalId = dto.NationalId, // TODO: Encrypt this! Currently stored in plaintext.
            AddressLine1 = dto.AddressLine1,
            City = dto.City,
            Country = dto.Country,
            CreatedOn = DateTime.UtcNow,
            LastUpdatedOn = DateTime.UtcNow,
            IsAnonymized = false
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // TODO: This log currently includes PII. We will fix this in the Secure Logging lecture.
        // SECURITY RISK: Logging full customer data including sensitive NationalId!
        _logger.LogInformation("Created new customer: {@Customer}", customer);

        // TODO: Create audit log entry
        // This will be implemented when we add IAuditLogger service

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
