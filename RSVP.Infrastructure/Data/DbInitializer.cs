using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RSVP.Application.Interfaces;
using RSVP.Domain.Entities;

namespace RSVP.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(RsvpDbContext context, IPasswordHasher passwordHasher)
        {
            // Ensure database is migrated
            await context.Database.MigrateAsync();

            // Seed Categories
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Свадьбы" },
                    new Category { Name = "Корпоративы" },
                    new Category { Name = "Дни рождения" },
                    new Category { Name = "Детские праздники" },
                    new Category { Name = "Юбилеи" },
                    new Category { Name = "Другие события" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            // Seed Templates
            if (!await context.Templates.AnyAsync())
            {
                var catList = await context.Categories.ToListAsync();
                var weddings = catList.FirstOrDefault(c => c.Name == "Свадьбы");
                var corporates = catList.FirstOrDefault(c => c.Name == "Корпоративы");
                var birthdays = catList.FirstOrDefault(c => c.Name == "Дни рождения");
                var children = catList.FirstOrDefault(c => c.Name == "Детские праздники");
                var anniversaries = catList.FirstOrDefault(c => c.Name == "Юбилеи");
                var others = catList.FirstOrDefault(c => c.Name == "Другие события");

                var defaultCatId = catList.FirstOrDefault()?.Id ?? 1;

                var templates = new List<Template>
                {
                    new Template
                    {
                        Title = "Золотая роскошь",
                        Description = "Элегантное свадебное приглашение с золотым тиснением и классической каллиграфией. Идеально для премиум свадеб.",
                        Price = 450,
                        ImageUrl = "/images/wedding_luxury.jpg",
                        CategoryId = weddings?.Id ?? defaultCatId,
                        Prices = new TemplatePrices { En = 99, Ru = 7900, Hy = 38000, Ka = 270 }
                    },
                    new Template
                    {
                        Title = "Бохо шик",
                        Description = "Пригласительное в стиле Бохо с акварельными пампасными травами и нежными цветами. Легкий, воздушный дизайн.",
                        Price = 350,
                        ImageUrl = "/images/wedding_boho.jpg",
                        CategoryId = weddings?.Id ?? defaultCatId,
                        Prices = new TemplatePrices { En = 77, Ru = 6100, Hy = 30000, Ka = 210 }
                    },
                    new Template
                    {
                        Title = "Минимализм",
                        Description = "Современное минималистичное приглашение на свадьбу. Чистая типографика и стильные отступы.",
                        Price = 290,
                        ImageUrl = "/images/wedding_minimal.jpg",
                        CategoryId = weddings?.Id ?? defaultCatId,
                        Prices = new TemplatePrices { En = 64, Ru = 5100, Hy = 24000, Ka = 170 }
                    },
                    new Template
                    {
                        Title = "Строгий корпоративный",
                        Description = "Приглашение на корпоративное мероприятие в строгом бизнес-стиле с геометрическими линиями.",
                        Price = 300,
                        ImageUrl = "/images/corporate_classic.jpg",
                        CategoryId = corporates?.Id ?? defaultCatId,
                        Prices = new TemplatePrices { En = 66, Ru = 5300, Hy = 25000, Ka = 180 }
                    },
                    new Template
                    {
                        Title = "Неоновая вечеринка",
                        Description = "Яркое приглашение на день рождения или корпоратив в стиле неонового свечения и современных градиентов.",
                        Price = 320,
                        ImageUrl = "/images/birthday_neon.jpg",
                        CategoryId = birthdays?.Id ?? defaultCatId,
                        Prices = new TemplatePrices { En = 70, Ru = 5600, Hy = 27000, Ka = 190 }
                    },
                    new Template
                    {
                        Title = "Сказочный лес",
                        Description = "Милое детское приглашение на день рождения с лесными зверятами и акварельными иллюстрациями деревьев.",
                        Price = 250,
                        ImageUrl = "/images/kids_forest.jpg",
                        CategoryId = children?.Id ?? defaultCatId,
                        Prices = new TemplatePrices { En = 55, Ru = 4400, Hy = 21000, Ka = 150 }
                    }
                };

                await context.Templates.AddRangeAsync(templates);
                await context.SaveChangesAsync();
            }
            else
            {
                var existingTemplates = await context.Templates.ToListAsync();
                if (existingTemplates.All(t => t.Prices.En == 0 && t.Prices.Ru == 0 && t.Prices.Hy == 0 && t.Prices.Ka == 0))
                {
                    foreach (var t in existingTemplates)
                    {
                        if (t.Title == "Золотая роскошь") { t.Prices = new TemplatePrices { En = 99, Ru = 7900, Hy = 38000, Ka = 270 }; }
                        else if (t.Title == "Бохо шик") { t.Prices = new TemplatePrices { En = 77, Ru = 6100, Hy = 30000, Ka = 210 }; }
                        else if (t.Title == "Минимализм") { t.Prices = new TemplatePrices { En = 64, Ru = 5100, Hy = 24000, Ka = 170 }; }
                        else if (t.Title == "Строгий корпоративный") { t.Prices = new TemplatePrices { En = 66, Ru = 5300, Hy = 25000, Ka = 180 }; }
                        else if (t.Title == "Неоновая вечеринка") { t.Prices = new TemplatePrices { En = 70, Ru = 5600, Hy = 27000, Ka = 190 }; }
                        else if (t.Title == "Сказочный лес") { t.Prices = new TemplatePrices { En = 55, Ru = 4400, Hy = 21000, Ka = 150 }; }
                    }
                    await context.SaveChangesAsync();
                }
            }

            // Seed Admin User
            if (!await context.Admins.AnyAsync())
            {
                var admin = new Admin
                {
                    Username = "admin",
                    PasswordHash = passwordHasher.HashPassword("5AA60D589ED12ECBCEF784550590A9999F0C2E6246086D70544988E52439B2FB") 
                };

                await context.Admins.AddAsync(admin);
                await context.SaveChangesAsync();
            }
        }
    }
}
