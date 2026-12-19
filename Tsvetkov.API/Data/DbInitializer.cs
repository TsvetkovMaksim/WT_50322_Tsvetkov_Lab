using Microsoft.EntityFrameworkCore;
using Tsvetkov.Domain.Entities;

namespace Tsvetkov.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.MigrateAsync();
            if (await context.Categories.AnyAsync() || await context.Dancers.AnyAsync())
                return;

            var uri = (app.Configuration["ApiBaseUrl"] ?? "https://localhost:7002/").TrimEnd('/') + "/";
            var categories = new Category[]
            {
                new() { Name = "Juniors", NormalizedName = "juniors" },
                new() { Name = "Juveniles", NormalizedName = "juveniles" },
                new() { Name = "Open Class", NormalizedName = "open-class" },
                new() { Name = "Kids", NormalizedName = "kids" }
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            var dancers = new List<Dancer>
            {
                new() { Name = "Иван", Surname = "Иванов", Height = 165, Age = 14,
                    Description = "Танцор группы Juniors", Image = uri + "Images/dancer1.png",
                    CategoryId = categories.First(c => c.NormalizedName == "juniors").Id },
                new() { Name = "Анна", Surname = "Петрова", Height = 140, Age = 10,
                    Description = "Танцор группы Juveniles", Image = uri + "Images/dancer2.png",
                    CategoryId = categories.First(c => c.NormalizedName == "juveniles").Id },
                new() { Name = "Максим", Surname = "Сидоров", Height = 180, Age = 21,
                    Description = "Танцор группы Open Class", Image = uri + "Images/dancer3.png",
                    CategoryId = categories.First(c => c.NormalizedName == "open-class").Id },
                new() { Name = "Мария", Surname = "Смирнова", Height = 120, Age = 7,
                    Description = "Танцор группы Kids", Image = uri + "Images/dancer4.png",
                    CategoryId = categories.First(c => c.NormalizedName == "kids").Id }
            };
            await context.Dancers.AddRangeAsync(dancers);
            await context.SaveChangesAsync();
        }
    }
}
