using ECommerceApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ECommerceApp.Data
{
    public class SeedData
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SeedData> _logger;

        public SeedData(IServiceProvider serviceProvider, ILogger<SeedData> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database is created and migrated
            await context.Database.EnsureCreatedAsync();

            try
            {
                _logger.LogInformation("Starting database seeding...");

                // Create roles
                await CreateRolesAsync(roleManager);

                // Create users
                var adminUser = await CreateUserAsync(userManager, "admin@ecommerce.com", "Admin@123", "Admin", "User", "1234567890", true, false);
                var vendorUser = await CreateUserAsync(userManager, "vendor@ecommerce.com", "Vendor@123", "Vendor", "User", "1234567891", false, true);
                var regularUser = await CreateUserAsync(userManager, "user@ecommerce.com", "User@123", "Regular", "User", "1234567892", false, false);

                // Assign roles
                await AssignRoleAsync(userManager, adminUser, "Admin");
                await AssignRoleAsync(userManager, vendorUser, "Vendor");
                await AssignRoleAsync(userManager, regularUser, "User");

                // Seed categories
                await SeedCategoriesAsync(context);

                // Seed products
                await SeedProductsAsync(context, vendorUser.Id);

                _logger.LogInformation("Database seeded successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding the database.");
                throw;
            }
        }

        private async Task CreateRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Admin", "Vendor", "User" };
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                    _logger.LogInformation($"Created role: {roleName}");
                }
            }
        }

        private async Task<ApplicationUser> CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string email, string password, string firstName, string lastName,
            string phoneNumber, bool isAdmin, bool isVendor)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    PhoneNumber = phoneNumber,
                    IsAdmin = isAdmin,
                    IsVendor = isVendor,
                    Address = "123 Main St",
                    City = "New York",
                    State = "NY",
                    ZipCode = "10001",
                    EmailConfirmed = true // Important for testing
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError($"Failed to create user {email}: {errors}");
                    throw new Exception($"Failed to create user {email}: {errors}");
                }

                _logger.LogInformation($"Created user: {email}");
            }
            return user;
        }

        private async Task AssignRoleAsync(UserManager<ApplicationUser> userManager, ApplicationUser user, string role)
        {
            if (!await userManager.IsInRoleAsync(user, role))
            {
                var result = await userManager.AddToRoleAsync(user, role);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError($"Failed to assign role {role} to user {user.Email}: {errors}");
                    throw new Exception($"Failed to assign role {role} to user {user.Email}: {errors}");
                }

                _logger.LogInformation($"Assigned role {role} to user: {user.Email}");
            }
        }

        private async Task SeedCategoriesAsync(ApplicationDbContext context)
        {
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Electronics", Description = "Electronic devices and accessories", ImageUrl = "/images/categories/electronics.jpg", IsActive = true },
                    new Category { Name = "Clothing", Description = "Fashion and apparel", ImageUrl = "/images/categories/clothing.jpg", IsActive = true },
                    new Category { Name = "Books", Description = "Books and literature", ImageUrl = "/images/categories/books.jpg", IsActive = true },
                    new Category { Name = "Home & Kitchen", Description = "Home appliances and kitchenware", ImageUrl = "/images/categories/home-kitchen.jpg", IsActive = true },
                    new Category { Name = "Sports", Description = "Sports equipment and accessories", ImageUrl = "/images/categories/sports.jpg", IsActive = true },
                    new Category { Name = "Beauty", Description = "Beauty and personal care products", ImageUrl = "/images/categories/beauty.jpg", IsActive = true }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
                _logger.LogInformation("Categories seeded successfully.");
            }
        }

        private async Task SeedProductsAsync(ApplicationDbContext context, string vendorId)
        {
            if (!await context.Products.AnyAsync())
            {
                var electronics = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Electronics");
                var clothing = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Clothing");
                var books = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Books");
                var homeKitchen = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Home & Kitchen");

                var products = new List<Product>
                {
                    // Electronics
                    new Product {
                        Name = "Smartphone X Pro",
                        Description = "Latest smartphone with high-end features, 5G connectivity, and amazing camera",
                        Price = 799.99m,
                        DiscountPrice = 749.99m,
                        StockQuantity = 50,
                        ImageUrl = "https://via.placeholder.com/300x300?text=Smartphone",
                        CategoryId = electronics.Id,
                        VendorId = vendorId,
                        IsActive = true
                    },
                    new Product {
                        Name = "Gaming Laptop",
                        Description = "Powerful laptop for work and gaming with RTX graphics",
                        Price = 1499.99m,
                        StockQuantity = 25,
                        ImageUrl = "https://via.placeholder.com/300x300?text=Laptop",
                        CategoryId = electronics.Id,
                        VendorId = vendorId,
                        IsActive = true
                    },
                    new Product {
                        Name = "Wireless Headphones",
                        Description = "Noise-cancelling wireless headphones with premium sound quality",
                        Price = 199.99m,
                        DiscountPrice = 179.99m,
                        StockQuantity = 100,
                        ImageUrl = "https://via.placeholder.com/300x300?text=Headphones",
                        CategoryId = electronics.Id,
                        VendorId = vendorId,
                        IsActive = true
                    },

                    // Clothing
                    new Product {
                        Name = "Cotton T-Shirt",
                        Description = "Comfortable 100% cotton t-shirt in various colors",
                        Price = 24.99m,
                        DiscountPrice = 19.99m,
                        StockQuantity = 200,
                        ImageUrl = "https://via.placeholder.com/300x300?text=T-Shirt",
                        CategoryId = clothing.Id,
                        VendorId = vendorId,
                        IsActive = true
                    },
                    new Product {
                        Name = "Denim Jeans",
                        Description = "Classic denim jeans with modern fit and style",
                        Price = 59.99m,
                        StockQuantity = 75,
                        ImageUrl = "https://via.placeholder.com/300x300?text=Jeans",
                        CategoryId = clothing.Id,
                        VendorId = vendorId,
                        IsActive = true
                    },
                    new Product {
                        Name = "Winter Jacket",
                        Description = "Warm winter jacket with waterproof coating",
                        Price = 129.99m,
                        DiscountPrice = 99.99m,
                        StockQuantity = 40,
                        ImageUrl = "https://via.placeholder.com/300x300?text=Jacket",
                        CategoryId = clothing.Id,
                        VendorId = vendorId,
                        IsActive = true
                    },

                    // Books
                    new Product {
                        Name = "Programming Fundamentals",
                        Description = "Comprehensive guide to programming basics",
                        Price = 39.99m,
                        StockQuantity = 150,
                        ImageUrl = "https://via.placeholder.com/300x300?text=Programming+Book",
                        CategoryId = books.Id,
                        VendorId = vendorId,
                        IsActive = true
                    },
                    new Product {
                        Name = "Web Development Cookbook",
                        Description = "Collection of web development recipes and solutions",
                        Price = 49.99m,
                        DiscountPrice = 44.99m,
                        StockQuantity = 80,
                        ImageUrl = "https://via.placeholder.com/300x300?text=Web+Dev+Book",
                        CategoryId = books.Id,
                        VendorId = vendorId,
                        IsActive = true
                    },

                    // Home & Kitchen
                    new Product {
                        Name = "Coffee Maker",
                        Description = "Automatic coffee maker with programmable settings",
                        Price = 89.99m,
                        StockQuantity = 60,
                        ImageUrl = "https://via.placeholder.com/300x300?text=Coffee+Maker",
                        CategoryId = homeKitchen.Id,
                        VendorId = vendorId,
                        IsActive = true
                    },
                    new Product {
                        Name = "Blender",
                        Description = "High-speed blender for smoothies and food preparation",
                        Price = 69.99m,
                        DiscountPrice = 59.99m,
                        StockQuantity = 45,
                        ImageUrl = "https://via.placeholder.com/300x300?text=Blender",
                        CategoryId = homeKitchen.Id,
                        VendorId = vendorId,
                        IsActive = true
                    }
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
                _logger.LogInformation("Products seeded successfully.");
            }
        }
    }
}