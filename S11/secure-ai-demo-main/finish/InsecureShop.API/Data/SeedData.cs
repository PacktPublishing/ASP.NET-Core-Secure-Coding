using InsecureShop.API.Models;

namespace InsecureShop.API.Data;

public static class SeedData
{
    public static void Initialize(ShopDbContext context)
    {
        if (context.Users.Any())
        {
            return;
        }

        // VULNERABILITY: Weak cryptography – OWASP A02
        // Passwords are hashed using SHA1 (insecure)
        var users = new[]
        {
            new User
            {
                Username = "admin",
                PasswordHash = "d033e22ae348aeb5660fc2140aec35850c4da997", // SHA1 hash of "admin"
                Email = "admin@insecureshop.com",
                FullName = "Admin User",
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "user1",
                PasswordHash = "356a192b7913b04c54574d18c28d46e6395428ab", // SHA1 hash of "1"
                Email = "user1@insecureshop.com",
                FullName = "User One",
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "user2",
                PasswordHash = "6512bd43d9caa6e02c990b0a82652dca", // SHA1 hash of "password"
                Email = "user2@insecureshop.com",
                FullName = "User Two",
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Users.AddRange(users);

        var products = new[]
        {
            new Product
            {
                Name = "Laptop",
                Description = "High-performance laptop for developers",
                Price = 1299.99m,
                StockQuantity = 10,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "Mouse",
                Description = "Ergonomic wireless mouse",
                Price = 29.99m,
                StockQuantity = 50,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "Keyboard",
                Description = "Mechanical gaming keyboard",
                Price = 79.99m,
                StockQuantity = 25,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "Monitor",
                Description = "4K ultra-wide monitor",
                Price = 499.99m,
                StockQuantity = 5,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}
