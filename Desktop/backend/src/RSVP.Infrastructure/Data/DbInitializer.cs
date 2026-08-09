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

            // 1. Clean up deleted templates (e.g. 'Неоновая вечеринка')
            var neonPartyTemplates = await context.Templates
                .Where(t => t.Title == "Неоновая вечеринка" || t.ImageUrl == "/images/birthday_neon.jpg")
                .ToListAsync();
            if (neonPartyTemplates.Any())
            {
                foreach (var neonTemp in neonPartyTemplates)
                {
                    var ordersToUpdate = await context.Orders.Where(o => o.TemplateId == neonTemp.Id).ToListAsync();
                    foreach (var order in ordersToUpdate)
                    {
                        order.TemplateId = null;
                    }
                    context.Templates.Remove(neonTemp);
                }
                await context.SaveChangesAsync();
            }

            // 2. Rename existing templates explicitly if needed
            var currentDbTemplates = await context.Templates.ToListAsync();
            foreach (var t in currentDbTemplates)
            {
                if (t.Title == "Бохо шик" || t.ImageUrl == "/images/wedding_boho.jpg")
                {
                    t.Title = "Classic";
                }
                else if (t.Title == "Сказочный лес")
                {
                    t.Title = "Magical Party";
                }
            }
            await context.SaveChangesAsync();

            // 3. Upsert target templates
            var existingTemplates = await context.Templates.OrderBy(t => t.Title == "Золотая роскошь" ? 0 : 1).ThenBy(t => t.Id).ToListAsync();
            var catList = await context.Categories.ToListAsync();

            var weddings = catList.FirstOrDefault(c => c.Name == "Свадьбы");
            var corporates = catList.FirstOrDefault(c => c.Name == "Корпоративы");
            var birthdays = catList.FirstOrDefault(c => c.Name == "Дни рождения");
            var children = catList.FirstOrDefault(c => c.Name == "Детские праздники");
            var defaultCatId = catList.FirstOrDefault()?.Id ?? 1;

            var targetTemplates = new List<Template>
            {
                new Template
                {
                    Title = "Золотая роскошь",
                    Description = "Элегантное свадебное приглашение с золотым тиснением и классической каллиграфией. Идеально для премиум свадеб.",
                    Price = 4299M,
                    ImageUrl = "/images/wedding_luxury.jpg",
                    CategoryId = weddings?.Id ?? defaultCatId,
                    Prices = new TemplatePrices { En = 53.49M, Ru = 4299M, Hy = 19999M, Ka = 139M }
                },
                new Template
                {
                    Title = "Classic",
                    Description = "Пригласительное в стиле Classic с акварельными пампасными травами и нежными цветами. Легкий, воздушный дизайн.",
                    Price = 3399M,
                    ImageUrl = "/images/wedding_boho.jpg",
                    CategoryId = weddings?.Id ?? defaultCatId,
                    Prices = new TemplatePrices { En = 41.99M, Ru = 3399M, Hy = 15999M, Ka = 109M }
                },
                new Template
                {
                    Title = "Минимализм",
                    Description = "Современное минималистичное приглашение на свадьбу. Чистая типографика и стильные отступы.",
                    Price = 4299M,
                    ImageUrl = "/images/wedding_minimal.jpg",
                    CategoryId = weddings?.Id ?? defaultCatId,
                    Prices = new TemplatePrices { En = 53.49M, Ru = 4299M, Hy = 19999M, Ka = 139M }
                },
                new Template
                {
                    Title = "Строгий корпоративный",
                    Description = "Приглашение на корпоративное мероприятие в строгом бизнес-стиле с геометрическими линиями.",
                    Price = 4299M,
                    ImageUrl = "/images/corporate_classic.jpg",
                    CategoryId = corporates?.Id ?? defaultCatId,
                    Prices = new TemplatePrices { En = 53.49M, Ru = 4299M, Hy = 19999M, Ka = 139M }
                },
                new Template
                {
                    Title = "Magical Party",
                    Description = "Милое детское приглашение на день рождения с лесными зверятами и акварельными иллюстрациями деревьев.",
                    Price = 1555M,
                    ImageUrl = "/images/kids_forest.jpg",
                    CategoryId = children?.Id ?? defaultCatId,
                    Prices = new TemplatePrices { En = 19.99M, Ru = 1555M, Hy = 6999M, Ka = 50M }
                },
                new Template
                {
                    Title = "The Letter",
                    Description = "Элегантное вертикальное цифровое свадебное приглашение в стиле высокой моды и премиальной типографики.",
                    Price = 4299M,
                    ImageUrl = "/images/the_letter_hero.png",
                    CategoryId = weddings?.Id ?? defaultCatId,
                    Prices = new TemplatePrices { En = 53.49M, Ru = 4299M, Hy = 19999M, Ka = 139M }
                }
            };

            foreach (var target in targetTemplates)
            {
                var existing = existingTemplates.FirstOrDefault(t => t.Title == target.Title || t.ImageUrl == target.ImageUrl);
                if (existing != null)
                {
                    existing.Title = target.Title;
                    existing.Description = target.Description;
                    existing.Price = target.Price;
                    existing.ImageUrl = target.ImageUrl;
                    existing.CategoryId = target.CategoryId;
                    existing.Prices = target.Prices;
                }
                else
                {
                    await context.Templates.AddAsync(target);
                }
            }

            await context.SaveChangesAsync();

            // Seed Admin User
            if (!await context.Admins.AnyAsync())
            {
                var admin = new Admin
                {
                    Username = "admin",
                    PasswordHash = passwordHasher.HashPassword(
                        "5AA60D589ED12ECBCEF784550590A9999F0C2E6246086D70544988E52439B2FB"
                    )
                };

                await context.Admins.AddAsync(admin);
                await context.SaveChangesAsync();
            }
        }
    }
}