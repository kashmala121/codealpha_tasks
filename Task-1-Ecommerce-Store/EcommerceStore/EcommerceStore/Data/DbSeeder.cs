using EcommerceStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcommerceStore.Data
{
    /// <summary>
    /// Seeds roles, a default admin account, and demo catalog/testimonial data
    /// so the app is browsable immediately after the first migration.
    /// Called once from Program.cs at startup.
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

            await context.Database.MigrateAsync();

            // ---------- Roles ----------
            string[] roles = { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // ---------- Default Admin ----------
            const string adminEmail = "admin@ecommercestore.com";
            const string adminPassword = "Admin@12345"; // Change immediately after first login in production

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Store Administrator",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    logger.LogInformation("Seeded default admin account: {Email}", adminEmail);
                }
                else
                {
                    logger.LogError("Failed to seed admin user: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            // ---------- Categories ----------
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new() { Name = "Men's Fashion", Slug = "mens-fashion", Description = "Shirts, trousers, jackets and more for men.", ImageUrl = "https://i.dummyjson.com/data/products/54/thumbnail.jpg" },
                    new() { Name = "Women's Fashion", Slug = "womens-fashion", Description = "Dresses, tops and accessories for women.", ImageUrl = "https://i.dummyjson.com/data/products/45/thumbnail.jpg" },
                    new() { Name = "Electronics", Slug = "electronics", Description = "Gadgets, audio, and smart devices.", ImageUrl = "https://cdn.dummyjson.com/products/images/mobile-accessories/Apple%20AirPods%20Max%20Silver/thumbnail.png" },
                    new() { Name = "Footwear", Slug = "footwear", Description = "Sneakers, boots, and sandals.", ImageUrl = "https://i.dummyjson.com/data/products/47/thumbnail.jpeg" },
                    new() { Name = "Home & Living", Slug = "home-living", Description = "Décor and everyday essentials for your home.", ImageUrl = "https://i.dummyjson.com/data/products/28/thumbnail.jpg" },
                    new() { Name = "Accessories", Slug = "accessories", Description = "Bags, watches, and jewelry.", ImageUrl = "https://cdn.dummyjson.com/products/images/mens-watches/Rolex%20Submariner%20Watch/thumbnail.png" },
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
                logger.LogInformation("Seeded {Count} categories", categories.Count);
            }

            // ---------- Products ----------
            if (!await context.Products.AnyAsync())
            {
                var cat = await context.Categories.ToDictionaryAsync(c => c.Slug, c => c.CategoryId);

                var products = new List<Product>
                {
                    new() { Name = "Classic Oxford Shirt", Slug = "classic-oxford-shirt", SKU = "MF-0001", Description = "A timeless tailored-fit oxford shirt made from 100% breathable cotton, perfect for both office and casual wear.", ShortDescription = "Tailored-fit 100% cotton shirt.", Price = 39.99m, CompareAtPrice = 54.99m, StockQuantity = 120, CategoryId = cat["mens-fashion"], ImageUrl = "https://i.dummyjson.com/data/products/54/thumbnail.jpg", IsFeatured = true, IsBestSeller = true },
                    new() { Name = "Slim Fit Chino Trousers", Slug = "slim-fit-chino-trousers", SKU = "MF-0002", Description = "Versatile slim-fit chinos crafted from stretch cotton twill for all-day comfort and a sharp silhouette.", ShortDescription = "Stretch cotton twill chinos.", Price = 44.50m, StockQuantity = 80, CategoryId = cat["mens-fashion"], ImageUrl = "https://loremflickr.com/500/500/chinos,trousers/all?lock=2", IsNewArrival = true },
                    new() { Name = "Floral Wrap Dress", Slug = "floral-wrap-dress", SKU = "WF-0001", Description = "Lightweight floral wrap dress with a flattering silhouette, ideal for summer days and evening outings.", ShortDescription = "Lightweight summer wrap dress.", Price = 59.99m, CompareAtPrice = 79.99m, StockQuantity = 60, CategoryId = cat["womens-fashion"], ImageUrl = "https://i.dummyjson.com/data/products/45/thumbnail.jpg", IsFeatured = true },
                    new() { Name = "High-Waist Denim Jeans", Slug = "high-waist-denim-jeans", SKU = "WF-0002", Description = "Premium stretch denim jeans with a flattering high-waist cut and tapered leg.", ShortDescription = "High-waist stretch denim.", Price = 49.99m, StockQuantity = 95, CategoryId = cat["womens-fashion"], ImageUrl = "https://loremflickr.com/500/500/jeans,denim/all?lock=4", IsBestSeller = true },
                    new() { Name = "Wireless Noise-Cancelling Headphones", Slug = "wireless-noise-cancelling-headphones", SKU = "EL-0001", Description = "Over-ear wireless headphones with active noise cancellation, 30-hour battery life, and studio-grade sound.", ShortDescription = "30-hr battery, ANC, Bluetooth 5.3.", Price = 129.99m, CompareAtPrice = 179.99m, StockQuantity = 45, CategoryId = cat["electronics"], ImageUrl = "https://cdn.dummyjson.com/products/images/mobile-accessories/Apple%20AirPods%20Max%20Silver/thumbnail.png", IsFeatured = true, IsBestSeller = true },
                    new() { Name = "Smart Fitness Watch", Slug = "smart-fitness-watch", SKU = "EL-0002", Description = "Track heart rate, sleep, and workouts with a bright AMOLED display and 7-day battery life.", ShortDescription = "AMOLED display, 7-day battery.", Price = 89.99m, StockQuantity = 70, CategoryId = cat["electronics"], ImageUrl = "https://loremflickr.com/500/500/smartwatch/all?lock=6", IsNewArrival = true },
                    new() { Name = "Portable Bluetooth Speaker", Slug = "portable-bluetooth-speaker", SKU = "EL-0003", Description = "Compact waterproof speaker with rich bass and 12-hour playtime, perfect for the outdoors.", ShortDescription = "Waterproof, 12-hr playtime.", Price = 34.99m, StockQuantity = 150, CategoryId = cat["electronics"], ImageUrl = "https://loremflickr.com/500/500/speaker,bluetooth/all?lock=7" },
                    new() { Name = "Running Sneakers", Slug = "running-sneakers", SKU = "FW-0001", Description = "Lightweight breathable running sneakers with responsive cushioning for everyday training.", ShortDescription = "Breathable, responsive cushioning.", Price = 74.99m, CompareAtPrice = 94.99m, StockQuantity = 100, CategoryId = cat["footwear"], ImageUrl = "https://i.dummyjson.com/data/products/47/thumbnail.jpeg", IsFeatured = true, IsBestSeller = true },
                    new() { Name = "Leather Chelsea Boots", Slug = "leather-chelsea-boots", SKU = "FW-0002", Description = "Handcrafted genuine leather Chelsea boots with an elastic side panel and durable rubber sole.", ShortDescription = "Genuine leather, elastic panel.", Price = 99.99m, StockQuantity = 40, CategoryId = cat["footwear"], ImageUrl = "https://loremflickr.com/500/500/boots,leather/all?lock=9", IsNewArrival = true },
                    new() { Name = "Ceramic Table Lamp", Slug = "ceramic-table-lamp", SKU = "HL-0001", Description = "Minimalist ceramic table lamp with a linen shade, adding warm ambient light to any room.", ShortDescription = "Minimalist ceramic base, linen shade.", Price = 42.00m, StockQuantity = 55, CategoryId = cat["home-living"], ImageUrl = "https://i.dummyjson.com/data/products/28/thumbnail.jpg" },
                    new() { Name = "Cotton Throw Blanket", Slug = "cotton-throw-blanket", SKU = "HL-0002", Description = "Soft woven cotton throw blanket, generously sized for the sofa or bed.", ShortDescription = "Soft woven cotton, 130x170cm.", Price = 28.99m, StockQuantity = 90, CategoryId = cat["home-living"], ImageUrl = "https://loremflickr.com/500/500/blanket,cotton/all?lock=11", IsNewArrival = true },
                    new() { Name = "Minimalist Leather Wallet", Slug = "minimalist-leather-wallet", SKU = "AC-0001", Description = "Slim genuine leather bifold wallet with RFID-blocking card slots.", ShortDescription = "RFID-blocking, genuine leather.", Price = 24.99m, StockQuantity = 200, CategoryId = cat["accessories"], ImageUrl = "https://loremflickr.com/500/500/wallet,leather/all?lock=12", IsBestSeller = true },
                    new() { Name = "Stainless Steel Chronograph Watch", Slug = "stainless-steel-chronograph-watch", SKU = "AC-0002", Description = "Elegant chronograph watch with a stainless steel case and sapphire-coated crystal glass.", ShortDescription = "Chronograph, sapphire crystal.", Price = 149.99m, CompareAtPrice = 199.99m, StockQuantity = 30, CategoryId = cat["accessories"], ImageUrl = "https://cdn.dummyjson.com/products/images/mens-watches/Rolex%20Submariner%20Watch/thumbnail.png", IsFeatured = true },
                    new() { Name = "Canvas Weekender Bag", Slug = "canvas-weekender-bag", SKU = "AC-0003", Description = "Durable canvas weekender bag with leather trims, perfect for short trips.", ShortDescription = "Canvas + leather trim.", Price = 64.99m, StockQuantity = 50, CategoryId = cat["accessories"], ImageUrl = "https://loremflickr.com/500/500/bag,canvas/all?lock=14", IsNewArrival = true },
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
                logger.LogInformation("Seeded {Count} products", products.Count);
            }

            // ---------- Testimonials ----------
            if (!await context.Testimonials.AnyAsync())
            {
                await context.Testimonials.AddRangeAsync(new List<Testimonial>
                {
                    new() { CustomerName = "Sarah Mitchell", CustomerTitle = "Verified Buyer", Message = "The quality exceeded my expectations and delivery was incredibly fast. This is now my go-to store!", Rating = 5 },
                    new() { CustomerName = "James Carter", CustomerTitle = "Verified Buyer", Message = "Excellent customer service and the products are exactly as described. Highly recommended.", Rating = 5 },
                    new() { CustomerName = "Aisha Khan", CustomerTitle = "Verified Buyer", Message = "Beautiful packaging, great prices, and the checkout process was smooth from start to finish.", Rating = 4 },
                    new() { CustomerName = "Daniel Lee", CustomerTitle = "Verified Buyer", Message = "I've ordered three times now and every experience has been consistently great.", Rating = 5 },
                });
                await context.SaveChangesAsync();
                logger.LogInformation("Seeded testimonials");
            }
        }
    }
}
