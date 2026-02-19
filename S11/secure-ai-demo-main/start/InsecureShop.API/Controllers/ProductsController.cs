using InsecureShop.API.Data;
using InsecureShop.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsecureShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ShopDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ShopDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // This endpoint is public and anyone can access it
    public IActionResult GetAll()
    {
        var products = _context.Products.ToList();
        return Ok(products);
    }

    [HttpGet("{id}")]
    // VULNERABILITY: Missing authorization check – OWASP A01
    public IActionResult GetById(int id)
    {
        // VULNERABILITY: No input validation – OWASP A03
        var product = _context.Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // No authentication required to create products
    public IActionResult Create([FromBody] CreateProductRequest request)
    {
        // VULNERABILITY: No input validation – OWASP A03
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        _context.SaveChanges();

        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogInformation($"Product created: {product.Name} at price: {product.Price}");

        return Ok(new { id = product.Id, message = "Product created" });
    }

    [HttpPut("{id}")]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // No authentication required to update products
    public IActionResult Update(int id, [FromBody] UpdateProductRequest request)
    {
        // VULNERABILITY: No input validation – OWASP A03
        var product = _context.Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound();

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;

        _context.SaveChanges();

        return Ok(new { message = "Product updated" });
    }

    [HttpDelete("{id}")]
    // VULNERABILITY: Missing authorization check – OWASP A01
    // No authentication required to delete products
    public IActionResult Delete(int id)
    {
        // VULNERABILITY: Possible SQL Injection – OWASP A03
        var query = $"SELECT * FROM Products WHERE Id = {id}";
        var product = _context.Products.FromSqlRaw(query).FirstOrDefault();

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);
        _context.SaveChanges();

        // VULNERABILITY: Sensitive data logged – OWASP A09
        _logger.LogWarning($"Product deleted: {product.Name} (ID: {product.Id})");

        return Ok(new { message = "Product deleted" });
    }

    [HttpGet("search")]
    // VULNERABILITY: Missing authorization check – OWASP A01
    public IActionResult Search([FromQuery] string term)
    {
        // VULNERABILITY: Possible SQL Injection – OWASP A03
        // VULNERABILITY: No input validation – OWASP A03
        var query = $"SELECT * FROM Products WHERE Name LIKE '%{term}%' OR Description LIKE '%{term}%'";
        var results = _context.Products.FromSqlRaw(query).ToList();

        return Ok(results);
    }
}

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

public class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
