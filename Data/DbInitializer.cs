using E_Greetings.Models.Entities;
using E_Greetings.Models;

namespace E_Greetings.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Look for any categories.
            if (!context.Users.Any(u => u.Role == "Admin"))
            {
                // Create Admin
                var admin = new Users
                {
                    UserId = Guid.NewGuid(),
                    Name = "Administrator",
                    Email = "admin@egreetings.com",
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    PasswordHash = HashPassword("Admin123!@#")
                };
                context.Users.Add(admin);
                context.SaveChanges();
            }

            if (context.Categories.Any())
            {
                return;   // DB has been seeded (categories check)
            }

            var categories = new Category[]
            {
                new Category{Name="Birthday", Description="Celebrate another year of life!", ImageUrl="https://placehold.co/400x300?text=Birthday", IsActive=true},
                new Category{Name="Wedding", Description="Share the joy of love and union.", ImageUrl="https://placehold.co/400x300?text=Wedding", IsActive=true},
                new Category{Name="NewYear", Description="Welcome the new year with hope.", ImageUrl="https://placehold.co/400x300?text=New+Year", IsActive=true},
                new Category{Name="Festivals", Description="Seasonal greetings for all.", ImageUrl="https://placehold.co/400x300?text=Festivals", IsActive=true},
                new Category{Name="Christmas", Description="Merry Christmas!", ImageUrl="https://placehold.co/400x300?text=Christmas", IsActive=true}
            };
            foreach (Category c in categories)
            {
                context.Categories.Add(c);
            }
            context.SaveChanges();

            // Templates depends on Categories, get their IDs
            var birthday = context.Categories.First(c => c.Name == "Birthday");
            var wedding = context.Categories.First(c => c.Name == "Wedding");
            var christmas = context.Categories.First(c => c.Name == "Christmas");

            var templates = new CardTemplate[]
            {
                new CardTemplate{Title="Balloons & Cake", Description="Classic birthday card with balloons.", ImageUrl="https://placehold.co/600x400?text=Balloons+Card", CategoryId=birthday.CategoryId},
                new CardTemplate{Title="Elegant Flowers", Description="Floral wedding invitation.", ImageUrl="https://placehold.co/600x400?text=Wedding+Flowers", CategoryId=wedding.CategoryId},
                new CardTemplate{Title="Snowy Night", Description="Silent night Christmas card.", ImageUrl="https://placehold.co/600x400?text=Snowy+Night", CategoryId=christmas.CategoryId}
            };
            foreach (CardTemplate t in templates)
            {
                context.CardTemplates.Add(t);
            }
            context.SaveChanges();
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }
    }
}
