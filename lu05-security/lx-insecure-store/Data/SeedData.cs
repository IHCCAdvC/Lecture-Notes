using InsecureStore.Models;

namespace InsecureStore.Data;

public static class SeedData
{
    public static void Initialize(InsecureStoreContext context)
    {
        if (!context.Users.Any())
        {
            context.Users.AddRange(
                new User
                {
                    Email = "admin@test.com",
                    Password = "Password123!",
                    DisplayName = "Store Admin",
                    IsAdmin = true
                },
                new User
                {
                    Email = "customer@test.com",
                    Password = "Password123!",
                    DisplayName = "Customer User",
                    IsAdmin = false
                }
            );
        }

        if (!context.Products.Any())
        {
            context.Products.AddRange(
                new Product
                {
                    Name = "Laptop",
                    Description = "A basic student laptop.",
                    Price = 799.99m,
                    InternalCost = 520.00m,
                    IsFeatured = true,
                    IsAdminOnly = false,
                    Discontinued = false
                },
                new Product
                {
                    Name = "Noise Cancelling Headphones",
                    Description = "Headphones for studying.",
                    Price = 149.99m,
                    InternalCost = 80.00m,
                    IsFeatured = false,
                    IsAdminOnly = false,
                    Discontinued = false
                },
                new Product
                {
                    Name = "Admin Prototype Device",
                    Description = "Internal product that customers should not see.",
                    Price = 9999.99m,
                    InternalCost = 4000.00m,
                    IsFeatured = false,
                    IsAdminOnly = true,
                    Discontinued = false
                }
            );
        }

        context.SaveChanges();

        if (!context.Reviews.Any())
        {
            var laptop = context.Products.First(p => p.Name == "Laptop");
            context.Reviews.AddRange(
                new Review
                {
                    ProductId = laptop.ProductId,
                    ReviewerName = "Alice",
                    Rating = 5,
                    Comment = "Great laptop for class projects."
                },
                new Review
                {
                    ProductId = laptop.ProductId,
                    ReviewerName = "Bob",
                    Rating = 4,
                    Comment = "Good value for the price."
                }
            );
        }

        if (!context.Orders.Any())
        {
            var customer = context.Users.First(u => u.Email == "customer@test.com");
            context.Orders.AddRange(
                new Order
                {
                    UserId = customer.UserId,
                    ItemName = "Laptop",
                    Total = 799.99m,
                    Status = "Processing",
                    CreatedAt = DateTime.Now.AddDays(-2)
                },
                new Order
                {
                    UserId = customer.UserId,
                    ItemName = "Noise Cancelling Headphones",
                    Total = 149.99m,
                    Status = "Shipped",
                    CreatedAt = DateTime.Now.AddDays(-1)
                }
            );
        }

        context.SaveChanges();
    }
}
