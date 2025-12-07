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
            // Electronics & Tech
            new Category { Name = "Smartphones", Description = "Mobile phones and smartphones", ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Laptops & Computers", Description = "Laptops, desktops and computer accessories", ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Audio & Headphones", Description = "Headphones, speakers and audio equipment", ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Cameras & Photography", Description = "Cameras, lenses and photography gear", ImageUrl = "https://images.unsplash.com/photo-1502920917128-1aa500764cbd?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Gaming", Description = "Video games, consoles and gaming accessories", ImageUrl = "https://images.unsplash.com/photo-1550745165-9bc0b252726f?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Wearable Technology", Description = "Smartwatches, fitness trackers and wearables", ImageUrl = "https://images.unsplash.com/photo-1551816230-ef5deaed4a26?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Home Appliances", Description = "Home and kitchen appliances", ImageUrl = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "TV & Home Theater", Description = "Televisions and home entertainment systems", ImageUrl = "https://images.unsplash.com/photo-1593359677879-a4bb92f829d1?w=500&h=300&fit=crop", IsActive = true },

            // Fashion & Clothing
            new Category { Name = "Men's Clothing", Description = "Clothing for men", ImageUrl = "https://images.unsplash.com/photo-1617137968427-85924c800a22?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Women's Clothing", Description = "Clothing for women", ImageUrl = "https://images.unsplash.com/photo-1499952127939-9bbf5af6c51c?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Kids & Baby", Description = "Clothing for kids and babies", ImageUrl = "https://images.unsplash.com/photo-1519457431-44ccd64a579b?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Shoes & Footwear", Description = "Shoes, sneakers and footwear", ImageUrl = "https://images.unsplash.com/photo-1549298916-b41d501d3772?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Accessories", Description = "Fashion accessories and jewelry", ImageUrl = "https://images.unsplash.com/photo-1594223274512-ad4803739b7c?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Sportswear", Description = "Athletic and sport clothing", ImageUrl = "https://images.unsplash.com/photo-1551698618-1dfe5d97d256?w=500&h=300&fit=crop", IsActive = true },

            // Home & Living
            new Category { Name = "Furniture", Description = "Home and office furniture", ImageUrl = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Home Decor", Description = "Home decoration and accessories", ImageUrl = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Kitchen & Dining", Description = "Kitchenware and dining essentials", ImageUrl = "https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Bed & Bath", Description = "Bedding and bathroom essentials", ImageUrl = "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Gardening & Outdoor", Description = "Garden tools and outdoor living", ImageUrl = "https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Lighting", Description = "Indoor and outdoor lighting", ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25856cd8c?w=500&h=300&fit=crop", IsActive = true },

            // Health & Beauty
            new Category { Name = "Skincare", Description = "Facial and body skincare products", ImageUrl = "https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Makeup & Cosmetics", Description = "Makeup and cosmetic products", ImageUrl = "https://images.unsplash.com/photo-1522335789203-aabd1fc54bc9?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Hair Care", Description = "Hair care products and styling tools", ImageUrl = "https://images.unsplash.com/photo-1560066984-138dadb4c035?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Fragrances", Description = "Perfumes and colognes", ImageUrl = "https://images.unsplash.com/photo-1541643600914-78b084683601?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Personal Care", Description = "Personal hygiene and care products", ImageUrl = "https://images.unsplash.com/photo-1556228578-8c89e6adf883?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Vitamins & Supplements", Description = "Health supplements and vitamins", ImageUrl = "https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=500&h=300&fit=crop", IsActive = true },

            // Sports & Outdoors
            new Category { Name = "Exercise Equipment", Description = "Fitness and exercise equipment", ImageUrl = "https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Outdoor Recreation", Description = "Camping and outdoor gear", ImageUrl = "https://images.unsplash.com/photo-1504851149312-7a075b496cc7?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Team Sports", Description = "Sports equipment for team games", ImageUrl = "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Cycling", Description = "Bicycles and cycling accessories", ImageUrl = "https://images.unsplash.com/photo-1488646953014-85cb44e25828?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Water Sports", Description = "Swimming and water sports equipment", ImageUrl = "https://images.unsplash.com/photo-1530549387789-4c1017266635?w=500&h=300&fit=crop", IsActive = true },

            // Other Categories
            new Category { Name = "Books & Media", Description = "Books, movies and music", ImageUrl = "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Toys & Games", Description = "Toys and games for all ages", ImageUrl = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Automotive", Description = "Car accessories and automotive parts", ImageUrl = "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Pet Supplies", Description = "Pet food and accessories", ImageUrl = "https://images.unsplash.com/photo-1450778869180-41d0601e046e?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Office Supplies", Description = "Office and school supplies", ImageUrl = "https://images.unsplash.com/photo-1586953208448-b95a79798f07?w=500&h=300&fit=crop", IsActive = true },
            new Category { Name = "Jewelry", Description = "Fine jewelry and watches", ImageUrl = "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?w=500&h=300&fit=crop", IsActive = true }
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
                // Get all categories
                var smartphones = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Smartphones");
                var laptops = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Laptops & Computers");
                var audio = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Audio & Headphones");
                var cameras = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Cameras & Photography");
                var gaming = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Gaming");
                var wearables = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Wearable Technology");
                var appliances = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Home Appliances");
                var tv = await context.Categories.FirstOrDefaultAsync(c => c.Name == "TV & Home Theater");
                var mensClothing = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Men's Clothing");
                var womensClothing = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Women's Clothing");
                var kids = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Kids & Baby");
                var shoes = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Shoes & Footwear");
                var accessories = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Accessories");
                var sportswear = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Sportswear");
                var furniture = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Furniture");
                var decor = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Home Decor");
                var kitchen = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Kitchen & Dining");
                var bedBath = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Bed & Bath");
                var skincare = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Skincare");
                var makeup = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Makeup & Cosmetics");
                var haircare = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Hair Care");
                var fragrances = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Fragrances");
                var exercise = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Exercise Equipment");
                var outdoor = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Outdoor Recreation");
                var books = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Books & Media");
                var toys = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Toys & Games");
                var automotive = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Automotive");
                var pets = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Pet Supplies");
                var office = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Office Supplies");
                var jewelry = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Jewelry");

                var products = new List<Product>
        {
            // Smartphones (8 products)
            new Product { Name = "iPhone 15 Pro", Description = "Latest Apple smartphone with A17 Pro chip", Price = 999.99m, DiscountPrice = 949.99m, StockQuantity = 50, ImageUrl = "https://store.storeimages.cdn-apple.com/4982/as-images.apple.com/is/iphone-15-pro-finish-select-202309-6-7inch-naturaltitanium?wid=5120&hei=2880&fmt=p-jpg&qlt=80&.v=1692846359318", CategoryId = smartphones.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Samsung Galaxy S24", Description = "Android flagship with advanced camera", Price = 849.99m, StockQuantity = 45, ImageUrl = "https://images.samsung.com/is/image/samsung/p6pim/levant/240115/gallery/levant-galaxy-s24-s928-sm-s928bztgmeb-thumb-539223522", CategoryId = smartphones.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Google Pixel 8", Description = "Pure Android experience with best-in-class camera", Price = 699.99m, DiscountPrice = 649.99m, StockQuantity = 60, ImageUrl = "https://store.google.com/magazine/static/prod/assets/commerce/pixel_8_pro_obsidian_1.jpg", CategoryId = smartphones.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "OnePlus 12", Description = "Fast and smooth Android experience", Price = 799.99m, StockQuantity = 40, ImageUrl = "https://image01.oneplus.net/ebp/202312/15/1-m00-3c-19-cpgm7wwnc3-afc9qaaih_8aav9s899.png", CategoryId = smartphones.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Xiaomi 14", Description = "Feature-packed smartphone at great value", Price = 599.99m, DiscountPrice = 549.99m, StockQuantity = 70, ImageUrl = "https://i01.appmifile.com/webfile/globalimg/products/pc/xiaomi-14/specs-header.png", CategoryId = smartphones.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "iPhone 14", Description = "Previous generation iPhone still powerful", Price = 699.99m, StockQuantity = 55, ImageUrl = "https://store.storeimages.cdn-apple.com/4982/as-images.apple.com/is/iphone-14-finish-select-202209-6-1inch-midnight?wid=5120&hei=2880&fmt=p-jpg&qlt=80&.v=1661026582322", CategoryId = smartphones.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Samsung Galaxy Z Flip5", Description = "Compact foldable smartphone", Price = 999.99m, DiscountPrice = 899.99m, StockQuantity = 30, ImageUrl = "https://images.samsung.com/is/image/samsung/p6pim/levant/230712/gallery/levant-galaxy-z-flip5-f731-sm-f731bzkamid-thumb-534866536", CategoryId = smartphones.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Motorola Edge 40", Description = "Mid-range smartphone with premium features", Price = 499.99m, StockQuantity = 65, ImageUrl = "https://motorolain.vtexassets.com/arquivos/ids/158674/motorola-edge-40-nero-1.png", CategoryId = smartphones.Id, VendorId = vendorId, IsActive = true },

            // Laptops & Computers (10 products)
            new Product { Name = "MacBook Pro 16\"", Description = "Professional laptop with M3 Max chip", Price = 2499.99m, StockQuantity = 25, ImageUrl = "https://store.storeimages.cdn-apple.com/4982/as-images.apple.com/is/mbp16-silver-select-202301?wid=904&hei=840&fmt=jpeg&qlt=90&.v=1671304673222", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Dell XPS 15", Description = "Windows ultrabook with OLED display", Price = 1899.99m, DiscountPrice = 1799.99m, StockQuantity = 30, ImageUrl = "https://i.dell.com/is/image/DellContent/content/dam/ss2/product-images/dell-client-products/notebooks/xps-notebooks/xps-15-9530/media-gallery/notebook-xps-15-9530-nt-touch-silver-gallery-1.psd?fmt=pjpg&pscan=auto&scl=1&wid=3333&hei=2222&qlt=100%2C0&resMode=sharp2&size=3333%2C2222", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "HP Spectre x360", Description = "2-in-1 convertible laptop", Price = 1399.99m, StockQuantity = 35, ImageUrl = "https://ssl-product-images.www8-hp.com/digmedialib/prodimg/lowres/c08586650.png", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Lenovo ThinkPad X1", Description = "Business laptop with superior keyboard", Price = 1599.99m, DiscountPrice = 1499.99m, StockQuantity = 28, ImageUrl = "https://p3-ofp.static.pub/fes/cms/2023/05/25/5z5z7nz6t5p7vx3x2v8h6t7c5k5c5k5.png", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "ASUS ROG Strix", Description = "Gaming laptop with RTX 4070", Price = 1999.99m, StockQuantity = 20, ImageUrl = "https://dlcdnwebimgs.asus.com/gain/4BE3A7A5-3C5F-4D1A-9D7B-1C1A1C1A1C1A", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Microsoft Surface Laptop 5", Description = "Sleek Windows laptop", Price = 1299.99m, StockQuantity = 32, ImageUrl = "https://cdn-dynmedia-1.microsoft.com/is/image/microsoftcorp/Surface-Laptop-5-1-1?wid=406&hei=230&fit=crop", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Acer Swift 3", Description = "Budget-friendly ultrabook", Price = 699.99m, DiscountPrice = 649.99m, StockQuantity = 50, ImageUrl = "https://static.acer.com/up/Resource/Acer/Laptops/Swift_3_14/Images/20230313/Acer-Swift_3_SF314-71_platinum-gray_modelpreview.png", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Razer Blade 15", Description = "Premium gaming laptop", Price = 2299.99m, StockQuantity = 18, ImageUrl = "https://assets2.razerzone.com/images/blade-15/og-image.jpg", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Gaming Desktop PC", Description = "High-performance gaming desktop", Price = 1599.99m, DiscountPrice = 1499.99m, StockQuantity = 15, ImageUrl = "https://www.nzxt.com/assets/cms/34299/1678748489-h9-flow-black-white-gallery-1.png?auto=format&fit=crop&h=600&w=800", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Mac Mini M2", Description = "Compact desktop computer", Price = 599.99m, StockQuantity = 40, ImageUrl = "https://store.storeimages.cdn-apple.com/4982/as-images.apple.com/is/mac-mini-hero-202301?wid=904&hei=840&fmt=jpeg&qlt=90&.v=1671431000838", CategoryId = laptops.Id, VendorId = vendorId, IsActive = true },

            // Audio & Headphones (8 products)
            new Product { Name = "Sony WH-1000XM5", Description = "Noise-cancelling wireless headphones", Price = 349.99m, DiscountPrice = 329.99m, StockQuantity = 60, ImageUrl = "https://www.sony.com/image/9c9a1a1f1a1a1a1a1a1a1a1a1a1a1a1a", CategoryId = audio.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "AirPods Pro 2", Description = "Apple's premium wireless earbuds", Price = 249.99m, StockQuantity = 80, ImageUrl = "https://store.storeimages.cdn-apple.com/4982/as-images.apple.com/is/MQD83?wid=572&hei=572&fmt=jpeg&qlt=95&.v=1660803972361", CategoryId = audio.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Bose QuietComfort 45", Description = "Comfortable noise-cancelling headphones", Price = 329.99m, StockQuantity = 45, ImageUrl = "https://assets.bose.com/content/dam/cloudassets/Bose_DAM/Web/consumer_electronics/global/products/headphones/qc45/product_silo_images/qc45_black_EC_01.psd/jcr:content/renditions/cq5dam.web.1280.1280.png", CategoryId = audio.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "JBL Flip 6", Description = "Portable Bluetooth speaker", Price = 129.99m, DiscountPrice = 119.99m, StockQuantity = 90, ImageUrl = "https://www.jbl.com/dw/image/v2/AAUJ_PRD/on/demandware.static/-/Sites-masterCatalog_Harman/default/dw7a1e1b1d/JBL_FLIP_6_HERO_BLUE_001.png?sw=537&sfrm=png", CategoryId = audio.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Samsung Galaxy Buds2", Description = "Wireless earbuds with great sound", Price = 149.99m, StockQuantity = 75, ImageUrl = "https://images.samsung.com/is/image/samsung/p6pim/levant/2108/gallery/levant-galaxy-buds2-r177-sm-r177nznamea-thumb-480742001", CategoryId = audio.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Sonos One", Description = "Smart speaker with voice control", Price = 219.99m, StockQuantity = 40, ImageUrl = "https://www.sonos.com/_next/image?url=https%3A%2F%2Fimages.prismic.io%2Fsonos%2F00c84185-7c2d-4a5e-8b2a-8f8b8f8b8f8b_sonos-one-black.png&w=640&q=80", CategoryId = audio.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Beats Studio Pro", Description = "Wireless headphones with spatial audio", Price = 349.99m, DiscountPrice = 299.99m, StockQuantity = 55, ImageUrl = "https://www.beatsbydre.com/content/dam/beats/web/product/headphones/studio-pro/plp/studio-pro-plp-black.png", CategoryId = audio.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Marshall Stanmore II", Description = "Bluetooth speaker with classic design", Price = 349.99m, StockQuantity = 30, ImageUrl = "https://marshall.com/on/demandware.static/-/Sites-zs-master-catalog/default/dw7a7a7a7a/images/marshall/stanmore-ii/black/stanmore-ii-black-01.png", CategoryId = audio.Id, VendorId = vendorId, IsActive = true },

            // Cameras & Photography (6 products)
            new Product { Name = "Canon EOS R5", Description = "Professional mirrorless camera", Price = 3899.99m, StockQuantity = 15, ImageUrl = "https://www.canon.com.au/-/media/images/products/cameras/eos-r5/eos-r5-front-angle-black.ashx", CategoryId = cameras.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Sony A7 IV", Description = "Full-frame mirrorless camera", Price = 2499.99m, DiscountPrice = 2399.99m, StockQuantity = 20, ImageUrl = "https://www.sony.com/image/9c9a1a1f1a1a1a1a1a1a1a1a1a1a1a1a", CategoryId = cameras.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Nikon Z6 II", Description = "Versatile mirrorless camera", Price = 1999.99m, StockQuantity = 18, ImageUrl = "https://www.nikon.com/en_MEA/product/digital-cameras/mirrorless/z-6-2", CategoryId = cameras.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "GoPro Hero 12", Description = "Action camera for adventures", Price = 399.99m, DiscountPrice = 349.99m, StockQuantity = 50, ImageUrl = "https://gopro.com/content/dam/gopro/product/hero12-black/hero12-black-product.png", CategoryId = cameras.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "DJI Mini 3 Pro", Description = "Compact drone with 4K camera", Price = 759.99m, StockQuantity = 25, ImageUrl = "https://www.dji.com/content/dam/dji/products/mini-3-pro/mini-3-pro.png", CategoryId = cameras.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Canon 24-70mm Lens", Description = "Professional zoom lens", Price = 1899.99m, StockQuantity = 12, ImageUrl = "https://www.canon.com.au/-/media/images/products/lenses/ef-24-70mm-f28l-ii-usm/ef-24-70mm-f28l-ii-usm-front.ashx", CategoryId = cameras.Id, VendorId = vendorId, IsActive = true },

            // Gaming (8 products)
            new Product { Name = "PlayStation 5", Description = "Next-gen gaming console", Price = 499.99m, StockQuantity = 35, ImageUrl = "https://gmedia.playstation.com/is/image/SIEPDC/ps5-product-thumbnail-01-en-14sep21", CategoryId = gaming.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Xbox Series X", Description = "Powerful gaming console", Price = 499.99m, StockQuantity = 30, ImageUrl = "https://img-prod-cms-rt-microsoft-com.akamaized.net/cms/api/am/imageFileData/RE4mRni", CategoryId = gaming.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Nintendo Switch OLED", Description = "Hybrid gaming console", Price = 349.99m, DiscountPrice = 329.99m, StockQuantity = 45, ImageUrl = "https://www.nintendo.com/eu/media/images/11_square_images/games_18/nintendo_switch_5/SQ_NSwitch_OLEDModel.jpg", CategoryId = gaming.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Gaming Monitor 27\"", Description = "144Hz gaming monitor", Price = 299.99m, StockQuantity = 40, ImageUrl = "https://images.samsung.com/is/image/samsung/p6pim/levant/lf27t450frmxme/gallery/levant-lf27t450frmxme-532213799", CategoryId = gaming.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Mechanical Gaming Keyboard", Description = "RGB mechanical keyboard", Price = 129.99m, DiscountPrice = 109.99m, StockQuantity = 60, ImageUrl = "https://www.corsair.com/us/en/media/catalog/product/c/o/corsair_k70_rgb_tkl_01.png", CategoryId = gaming.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Gaming Mouse", Description = "High-precision gaming mouse", Price = 79.99m, StockQuantity = 85, ImageUrl = "https://www.razer.com/assets/images/products/razer-basilisk-v3-pro/razer-basilisk-v3-pro-1.png", CategoryId = gaming.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Gaming Headset", Description = "7.1 surround sound headset", Price = 99.99m, StockQuantity = 55, ImageUrl = "https://www.steelseries.com/media/images/arctis-nova-pro-wireless/main.png", CategoryId = gaming.Id, VendorId = vendorId, IsActive = true },
            new Product { Name = "Gaming Chair", Description = "Ergonomic gaming chair", Price = 249.99m, DiscountPrice = 229.99m, StockQuantity = 25, ImageUrl = "https://www.secretlab.co.uk/_next/image?url=https%3A%2F%2Fcdn.secretlab.co%2Fimages%2Fproducts%2Ftitan-evo-2022%2Fsecretlab-titan-evo-2022-regular-black3.png&w=1200&q=75", CategoryId = gaming.Id, VendorId = vendorId, IsActive = true },

            // Men's Clothing (10 products)
           // Men's Clothing (10 products)
new Product { Name = "Men's Casual Shirt", Description = "Comfortable cotton casual shirt", Price = 39.99m, DiscountPrice = 34.99m, StockQuantity = 100, ImageUrl = "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's Dress Pants", Description = "Formal dress pants", Price = 59.99m, StockQuantity = 80, ImageUrl = "https://images.unsplash.com/photo-1473966968600-fa801b869a1a?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's Hoodie", Description = "Warm and comfortable hoodie", Price = 49.99m, StockQuantity = 120, ImageUrl = "https://images.unsplash.com/photo-1556821840-3a63f95609a7?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's Jacket", Description = "Stylish winter jacket", Price = 129.99m, DiscountPrice = 119.99m, StockQuantity = 60, ImageUrl = "https://images.unsplash.com/photo-1551028719-00167b16eac5?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's T-Shirt Pack", Description = "Pack of 3 basic t-shirts", Price = 29.99m, StockQuantity = 150, ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's Shorts", Description = "Casual summer shorts", Price = 34.99m, StockQuantity = 90, ImageUrl = "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's Sweater", Description = "Warm knit sweater", Price = 69.99m, DiscountPrice = 59.99m, StockQuantity = 70, ImageUrl = "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's Blazer", Description = "Formal blazer for occasions", Price = 149.99m, StockQuantity = 40, ImageUrl = "https://images.unsplash.com/photo-1594938298603-c8148c4dae35?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's Underwear Pack", Description = "Pack of 5 cotton underwear", Price = 24.99m, StockQuantity = 200, ImageUrl = "https://images.unsplash.com/photo-1582555172866-f73bb12a2ab3?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's Socks Pack", Description = "Pack of 6 pairs of socks", Price = 19.99m, StockQuantity = 180, ImageUrl = "https://images.unsplash.com/photo-1586351942667-5cf7d5f9c6c6?w=500&h=500&fit=crop", CategoryId = mensClothing.Id, VendorId = vendorId, IsActive = true },

// Women's Clothing (10 products)
new Product { Name = "Women's Summer Dress", Description = "Light and comfortable summer dress", Price = 49.99m, DiscountPrice = 44.99m, StockQuantity = 85, ImageUrl = "https://images.unsplash.com/photo-1595777457583-95e059d581b8?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's Jeans", Description = "Comfortable fit jeans", Price = 59.99m, StockQuantity = 95, ImageUrl = "https://images.unsplash.com/photo-1542272604-787c3835535d?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's Blouse", Description = "Elegant office blouse", Price = 39.99m, StockQuantity = 110, ImageUrl = "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's Cardigan", Description = "Soft and warm cardigan", Price = 45.99m, DiscountPrice = 39.99m, StockQuantity = 75, ImageUrl = "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's Skirt", Description = "Casual everyday skirt", Price = 34.99m, StockQuantity = 65, ImageUrl = "https://images.unsplash.com/photo-1595777457583-95e059d581b8?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's T-Shirt", Description = "Basic cotton t-shirt", Price = 19.99m, StockQuantity = 140, ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's Jacket", Description = "Stylish denim jacket", Price = 69.99m, StockQuantity = 55, ImageUrl = "https://images.unsplash.com/photo-1551028719-00167b16eac5?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's Leggings", Description = "Comfortable workout leggings", Price = 29.99m, DiscountPrice = 24.99m, StockQuantity = 120, ImageUrl = "https://images.unsplash.com/photo-1506629905607-e48b0e67d879?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's Sweater", Description = "Cozy winter sweater", Price = 54.99m, StockQuantity = 80, ImageUrl = "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's Pajama Set", Description = "Comfortable sleepwear set", Price = 39.99m, StockQuantity = 90, ImageUrl = "https://images.unsplash.com/photo-1582555172866-f73bb12a2ab3?w=500&h=500&fit=crop", CategoryId = womensClothing.Id, VendorId = vendorId, IsActive = true },

// Shoes & Footwear (8 products)
new Product { Name = "Running Shoes", Description = "Comfortable athletic running shoes", Price = 89.99m, DiscountPrice = 79.99m, StockQuantity = 70, ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500&h=500&fit=crop", CategoryId = shoes.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Men's Dress Shoes", Description = "Formal leather dress shoes", Price = 119.99m, StockQuantity = 45, ImageUrl = "https://images.unsplash.com/photo-1525966222134-fcfa99b8ae77?w=500&h=500&fit=crop", CategoryId = shoes.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Women's Heels", Description = "Elegant high heels", Price = 79.99m, StockQuantity = 60, ImageUrl = "https://images.unsplash.com/photo-1543163521-1bf539c55dd2?w=500&h=500&fit=crop", CategoryId = shoes.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Casual Sneakers", Description = "Everyday comfortable sneakers", Price = 59.99m, DiscountPrice = 49.99m, StockQuantity = 95, ImageUrl = "https://images.unsplash.com/photo-1606107557195-0e29a4b5b4aa?w=500&h=500&fit=crop", CategoryId = shoes.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Hiking Boots", Description = "Durable outdoor hiking boots", Price = 129.99m, StockQuantity = 35, ImageUrl = "https://images.unsplash.com/photo-1605348532760-6753d2c43329?w=500&h=500&fit=crop", CategoryId = shoes.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Sandals", Description = "Summer beach sandals", Price = 34.99m, StockQuantity = 110, ImageUrl = "https://images.unsplash.com/photo-1603487742131-4160ec999306?w=500&h=500&fit=crop", CategoryId = shoes.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Slip-on Loafers", Description = "Comfortable casual loafers", Price = 69.99m, StockQuantity = 50, ImageUrl = "https://images.unsplash.com/photo-1525966222134-fcfa99b8ae77?w=500&h=500&fit=crop", CategoryId = shoes.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Winter Boots", Description = "Warm waterproof winter boots", Price = 99.99m, DiscountPrice = 89.99m, StockQuantity = 40, ImageUrl = "https://images.unsplash.com/photo-1605348532760-6753d2c43329?w=500&h=500&fit=crop", CategoryId = shoes.Id, VendorId = vendorId, IsActive = true },

// Furniture (6 products)
new Product { Name = "Sofa", Description = "Comfortable 3-seater sofa", Price = 899.99m, DiscountPrice = 799.99m, StockQuantity = 15, ImageUrl = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=500&h=500&fit=crop", CategoryId = furniture.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Dining Table", Description = "6-person dining table", Price = 499.99m, StockQuantity = 12, ImageUrl = "https://images.unsplash.com/photo-1555041469-a586c61ea9bc?w=500&h=500&fit=crop", CategoryId = furniture.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Office Chair", Description = "Ergonomic office chair", Price = 199.99m, StockQuantity = 25, ImageUrl = "https://images.unsplash.com/photo-1586953208448-b95a79798f07?w=500&h=500&fit=crop", CategoryId = furniture.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Bookshelf", Description = "5-shelf wooden bookshelf", Price = 149.99m, DiscountPrice = 129.99m, StockQuantity = 30, ImageUrl = "https://images.unsplash.com/photo-1493932484895-752d1471eab5?w=500&h=500&fit=crop", CategoryId = furniture.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Bed Frame", Description = "Queen size bed frame", Price = 299.99m, StockQuantity = 18, ImageUrl = "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?w=500&h=500&fit=crop", CategoryId = furniture.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Coffee Table", Description = "Modern glass coffee table", Price = 179.99m, StockQuantity = 22, ImageUrl = "https://images.unsplash.com/photo-1555041469-a586c61ea9bc?w=500&h=500&fit=crop", CategoryId = furniture.Id, VendorId = vendorId, IsActive = true },

// Kitchen & Dining (8 products)
new Product { Name = "Non-Stick Cookware Set", Description = "10-piece non-stick cookware set", Price = 199.99m, DiscountPrice = 179.99m, StockQuantity = 35, ImageUrl = "https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=500&h=500&fit=crop", CategoryId = kitchen.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Kitchen Knife Set", Description = "8-piece professional knife set", Price = 149.99m, StockQuantity = 40, ImageUrl = "https://images.unsplash.com/photo-1593618998160-e34014e67549?w=500&h=500&fit=crop", CategoryId = kitchen.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Air Fryer", Description = "Digital air fryer with multiple functions", Price = 89.99m, StockQuantity = 50, ImageUrl = "https://images.unsplash.com/photo-1616077168075-ec5b0b5b5a5a?w=500&h=500&fit=crop", CategoryId = kitchen.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Stand Mixer", Description = "Powerful kitchen stand mixer", Price = 299.99m, DiscountPrice = 279.99m, StockQuantity = 20, ImageUrl = "https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=500&h=500&fit=crop", CategoryId = kitchen.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Dinnerware Set", Description = "16-piece ceramic dinnerware set", Price = 79.99m, StockQuantity = 45, ImageUrl = "https://images.unsplash.com/photo-1587334984005-5e1268c82c12?w=500&h=500&fit=crop", CategoryId = kitchen.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Food Processor", Description = "Multi-functional food processor", Price = 129.99m, StockQuantity = 30, ImageUrl = "https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=500&h=500&fit=crop", CategoryId = kitchen.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Coffee Maker", Description = "Programmable drip coffee maker", Price = 69.99m, DiscountPrice = 59.99m, StockQuantity = 55, ImageUrl = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?w=500&h=500&fit=crop", CategoryId = kitchen.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Blender", Description = "High-speed professional blender", Price = 99.99m, StockQuantity = 40, ImageUrl = "https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=500&h=500&fit=crop", CategoryId = kitchen.Id, VendorId = vendorId, IsActive = true },

// Skincare (6 products)
new Product { Name = "Vitamin C Serum", Description = "Brightening and anti-aging serum", Price = 29.99m, StockQuantity = 80, ImageUrl = "https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=500&h=500&fit=crop", CategoryId = skincare.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Moisturizing Cream", Description = "Daily hydrating face cream", Price = 24.99m, DiscountPrice = 19.99m, StockQuantity = 120, ImageUrl = "https://images.unsplash.com/photo-1556228578-8c89e6adf883?w=500&h=500&fit=crop", CategoryId = skincare.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Face Cleanser", Description = "Gentle daily face cleanser", Price = 18.99m, StockQuantity = 150, ImageUrl = "https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=500&h=500&fit=crop", CategoryId = skincare.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Sunscreen SPF 50", Description = "Broad spectrum sun protection", Price = 22.99m, StockQuantity = 95, ImageUrl = "https://images.unsplash.com/photo-1556228578-8c89e6adf883?w=500&h=500&fit=crop", CategoryId = skincare.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Face Mask", Description = "Hydrating sheet mask 5-pack", Price = 14.99m, StockQuantity = 110, ImageUrl = "https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=500&h=500&fit=crop", CategoryId = skincare.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Eye Cream", Description = "Anti-aging eye treatment", Price = 34.99m, DiscountPrice = 29.99m, StockQuantity = 70, ImageUrl = "https://images.unsplash.com/photo-1556228578-8c89e6adf883?w=500&h=500&fit=crop", CategoryId = skincare.Id, VendorId = vendorId, IsActive = true },

// Books & Media (6 products)
new Product { Name = "Bestselling Novel", Description = "Latest fiction bestseller", Price = 14.99m, DiscountPrice = 12.99m, StockQuantity = 200, ImageUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=500&h=500&fit=crop", CategoryId = books.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Cookbook", Description = "Collection of gourmet recipes", Price = 29.99m, StockQuantity = 85, ImageUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=500&h=500&fit=crop", CategoryId = books.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Children's Book", Description = "Illustrated children's storybook", Price = 9.99m, StockQuantity = 150, ImageUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=500&h=500&fit=crop", CategoryId = books.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Self-Help Book", Description = "Personal development guide", Price = 19.99m, DiscountPrice = 16.99m, StockQuantity = 120, ImageUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=500&h=500&fit=crop", CategoryId = books.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Science Fiction", Description = "Award-winning sci-fi novel", Price = 13.99m, StockQuantity = 95, ImageUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=500&h=500&fit=crop", CategoryId = books.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Biography", Description = "Inspiring life story", Price = 24.99m, StockQuantity = 75, ImageUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=500&h=500&fit=crop", CategoryId = books.Id, VendorId = vendorId, IsActive = true },

// Toys & Games (6 products)
new Product { Name = "Building Blocks Set", Description = "Educational building blocks", Price = 39.99m, DiscountPrice = 34.99m, StockQuantity = 60, ImageUrl = "https://images.unsplash.com/photo-1587654780291-39c9404d746b?w=500&h=500&fit=crop", CategoryId = toys.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Board Game", Description = "Family strategy board game", Price = 29.99m, StockQuantity = 45, ImageUrl = "https://images.unsplash.com/photo-1632501641765-e568d28b0013?w=500&h=500&fit=crop", CategoryId = toys.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Doll House", Description = "3-story doll house with furniture", Price = 79.99m, StockQuantity = 25, ImageUrl = "https://images.unsplash.com/photo-1587654780291-39c9404d746b?w=500&h=500&fit=crop", CategoryId = toys.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Remote Control Car", Description = "Wireless RC car", Price = 49.99m, DiscountPrice = 44.99m, StockQuantity = 40, ImageUrl = "https://images.unsplash.com/photo-1587654780291-39c9404d746b?w=500&h=500&fit=crop", CategoryId = toys.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Puzzle", Description = "1000-piece jigsaw puzzle", Price = 19.99m, StockQuantity = 70, ImageUrl = "https://images.unsplash.com/photo-1632501641765-e568d28b0013?w=500&h=500&fit=crop", CategoryId = toys.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Art Supplies Kit", Description = "Complete art set for kids", Price = 34.99m, StockQuantity = 55, ImageUrl = "https://images.unsplash.com/photo-1587654780291-39c9404d746b?w=500&h=500&fit=crop", CategoryId = toys.Id, VendorId = vendorId, IsActive = true },

// Pet Supplies (6 products)
new Product { Name = "Dog Food", Description = "Premium dry dog food 10kg", Price = 49.99m, DiscountPrice = 44.99m, StockQuantity = 80, ImageUrl = "https://images.unsplash.com/photo-1589923188651-268a9765e432?w=500&h=500&fit=crop", CategoryId = pets.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Cat Litter", Description = "Clumping cat litter 15kg", Price = 24.99m, StockQuantity = 95, ImageUrl = "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?w=500&h=500&fit=crop", CategoryId = pets.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Pet Bed", Description = "Comfortable orthopedic pet bed", Price = 39.99m, StockQuantity = 35, ImageUrl = "https://images.unsplash.com/photo-1450778869180-41d0601e046e?w=500&h=500&fit=crop", CategoryId = pets.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Dog Toy", Description = "Durable chew toy for dogs", Price = 12.99m, StockQuantity = 120, ImageUrl = "https://images.unsplash.com/photo-1589923188651-268a9765e432?w=500&h=500&fit=crop", CategoryId = pets.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Pet Carrier", Description = "Travel carrier for small pets", Price = 34.99m, DiscountPrice = 29.99m, StockQuantity = 25, ImageUrl = "https://images.unsplash.com/photo-1450778869180-41d0601e046e?w=500&h=500&fit=crop", CategoryId = pets.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Cat Scratching Post", Description = "Tall cat scratching post", Price = 29.99m, StockQuantity = 40, ImageUrl = "https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?w=500&h=500&fit=crop", CategoryId = pets.Id, VendorId = vendorId, IsActive = true },

// Office Supplies (6 products)
new Product { Name = "Notebook Set", Description = "Set of 5 premium notebooks", Price = 19.99m, StockQuantity = 150, ImageUrl = "https://images.unsplash.com/photo-1513475382585-d06e58bcb0e0?w=500&h=500&fit=crop", CategoryId = office.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Pen Set", Description = "12-color gel pen set", Price = 14.99m, DiscountPrice = 12.99m, StockQuantity = 200, ImageUrl = "https://images.unsplash.com/photo-1583485088034-697b5bc54ccd?w=500&h=500&fit=crop", CategoryId = office.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Desk Organizer", Description = "Multi-compartment desk organizer", Price = 24.99m, StockQuantity = 65, ImageUrl = "https://images.unsplash.com/photo-1586953208448-b95a79798f07?w=500&h=500&fit=crop", CategoryId = office.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Stapler", Description = "Heavy-duty office stapler", Price = 9.99m, StockQuantity = 110, ImageUrl = "https://images.unsplash.com/photo-1583485088034-697b5bc54ccd?w=500&h=500&fit=crop", CategoryId = office.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "File Folders", Description = "Pack of 50 colored file folders", Price = 16.99m, StockQuantity = 85, ImageUrl = "https://images.unsplash.com/photo-1513475382585-d06e58bcb0e0?w=500&h=500&fit=crop", CategoryId = office.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Whiteboard", Description = "Magnetic dry-erase whiteboard", Price = 34.99m, DiscountPrice = 29.99m, StockQuantity = 45, ImageUrl = "https://images.unsplash.com/photo-1586953208448-b95a79798f07?w=500&h=500&fit=crop", CategoryId = office.Id, VendorId = vendorId, IsActive = true },

// Jewelry (6 products)
new Product { Name = "Silver Necklace", Description = "Elegant sterling silver necklace", Price = 89.99m, StockQuantity = 30, ImageUrl = "https://images.unsplash.com/photo-1599643478518-a784e5dc4c8f?w=500&h=500&fit=crop", CategoryId = jewelry.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Gold Earrings", Description = "14k gold stud earrings", Price = 149.99m, DiscountPrice = 139.99m, StockQuantity = 25, ImageUrl = "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?w=500&h=500&fit=crop", CategoryId = jewelry.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Diamond Ring", Description = "Solitaire diamond ring", Price = 599.99m, StockQuantity = 10, ImageUrl = "https://images.unsplash.com/photo-1605100804763-247f67b3557e?w=500&h=500&fit=crop", CategoryId = jewelry.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Leather Watch", Description = "Classic leather strap watch", Price = 129.99m, StockQuantity = 35, ImageUrl = "https://images.unsplash.com/photo-1523170335258-f5ed11844a49?w=500&h=500&fit=crop", CategoryId = jewelry.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Bracelet Set", Description = "Set of 3 fashion bracelets", Price = 39.99m, DiscountPrice = 34.99m, StockQuantity = 50, ImageUrl = "https://images.unsplash.com/photo-1599643478518-a784e5dc4c8f?w=500&h=500&fit=crop", CategoryId = jewelry.Id, VendorId = vendorId, IsActive = true },
new Product { Name = "Pearl Earrings", Description = "Classic freshwater pearl earrings", Price = 79.99m, StockQuantity = 28, ImageUrl = "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?w=500&h=500&fit=crop", CategoryId = jewelry.Id, VendorId = vendorId, IsActive = true },
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
                _logger.LogInformation("Products seeded successfully.");
            }
        }

    }
}