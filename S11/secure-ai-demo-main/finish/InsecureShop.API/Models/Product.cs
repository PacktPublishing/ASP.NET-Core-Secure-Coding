namespace InsecureShop.API.Models;

public class Product
{
    public int Id { get; set; }
    
    // VULNERABILITY: No input validation – OWASP A03
    public string Name { get; set; } = string.Empty;
    
    // VULNERABILITY: No input validation – OWASP A03
    public string Description { get; set; } = string.Empty;
    
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
