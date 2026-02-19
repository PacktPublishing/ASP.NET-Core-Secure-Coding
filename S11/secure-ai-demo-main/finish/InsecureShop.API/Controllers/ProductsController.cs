using InsecureShop.API.Data;
using InsecureShop.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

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

    [Authorize(Policy = "RequireUser")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var products = _context.Products.ToList();
        return Ok(products);
    }

    [Authorize(Policy = "RequireUser")]
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        // VULNERABILITY: No input validation – OWASP A03
        var product = _context.Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [Authorize(Policy = "RequireUser")]
    [HttpPost]
    public IActionResult Create([FromBody] CreateProductRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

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

        _logger.LogInformation("Product created successfully");

        return Ok(new { id = product.Id, message = "Product created" });
    }

    [Authorize(Policy = "RequireUser")]
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] UpdateProductRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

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

    [Authorize(Policy = "RequireUser")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);
        _context.SaveChanges();

        _logger.LogWarning("Product deleted: ProductId={ProductId}", product.Id);

        return Ok(new { message = "Product deleted" });
    }

    [Authorize(Policy = "RequireUser")]
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length > 100)
            return BadRequest("Search term must be provided and less than 100 characters");

        var results = _context.Products
            .Where(p => p.Name.Contains(term) || p.Description.Contains(term))
            .ToList();

        return Ok(results);
    }
}

public class CreateProductRequest
{
    [Required(ErrorMessage = "Product name is required")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Product name must be 1-200 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be 0 or greater")]
    public int StockQuantity { get; set; }
}

public class UpdateProductRequest
{
    [Required(ErrorMessage = "Product name is required")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Product name must be 1-200 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be 0 or greater")]
    public int StockQuantity { get; set; }
}
