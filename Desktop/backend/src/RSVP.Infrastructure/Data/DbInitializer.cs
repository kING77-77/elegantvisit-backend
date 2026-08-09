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
                        Price = 4299M,
                        ImageUrl = "/images/wedding_luxury.jpg",
                        CategoryId = weddings?.Id ?? defaultCatId,
                        Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        }
                    },
                    new Template
                    {
                        Title = "Бохо шик",
                        Description = "Пригласительное в стиле Бохо с акварельными пампасными травами и нежными цветами. Легкий, воздушный дизайн.",
                        Price = 3399M,
                        ImageUrl = "/images/wedding_boho.jpg",
                        CategoryId = weddings?.Id ?? defaultCatId,
                        Prices = new TemplatePrices
                        {
                            En = 41.99M,
                            Ru = 3399M,
                            Hy = 15999M,
                            Ka = 109M
                        }
                    },
                    new Template
                    {
                        Title = "Минимализм",
                        Description = "Современное минималистичное приглашение на свадьбу. Чистая типографика и стильные отступы.",
                        Price = 4299M,
                        ImageUrl = "/images/wedding_minimal.jpg",
                        CategoryId = weddings?.Id ?? defaultCatId,
                        Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        }
                    },
                    new Template
                    {
                        Title = "Строгий корпоративный",
                        Description = "Приглашение на корпоративное мероприятие в строгом бизнес-стиле с геометрическими линиями.",
                        Price = 4299M,
                        ImageUrl = "/images/corporate_classic.jpg",
                        CategoryId = corporates?.Id ?? defaultCatId,
                        Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        }
                    },
                    new Template
                    {
                        Title = "Неоновая вечеринка",
                        Description = "Яркое приглашение на день рождения или корпоратив в стиле неонового свечения и современных градиентов.",
                        Price = 4299M,
                        ImageUrl = "/images/birthday_neon.jpg",
                        CategoryId = birthdays?.Id ?? defaultCatId,
                        Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        }
                    },
                    new Template
                    {
                        Title = "Magical Party",
                        Description = "Милое детское приглашение на день рождения с лесными зверятами и акварельными иллюстрациями деревьев.",
                        Price = 1555M,
                        ImageUrl = "/images/kids_forest.jpg",
                        CategoryId = children?.Id ?? defaultCatId,
                        Prices = new TemplatePrices
                        {
                            En = 19.99M,
                            Ru = 1555M,
                            Hy = 6999M,
                            Ka = 50M
                        }
                    },
                    new Template
                    {
                        Title = "The Letter",
                        Description = "Элегантное вертикальное цифровое свадебное приглашение в стиле высокой моды и премиальной типографики.",
                        Price = 4299M,
                        ImageUrl = "/images/the_letter_hero.png",
                        CategoryId = weddings?.Id ?? defaultCatId,
                        Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        }
                    }
                };

                await context.Templates.AddRangeAsync(templates);
                await context.SaveChangesAsync();
            }
            else
            {
                var existingTemplates = await context.Templates.ToListAsync();

                foreach (var t in existingTemplates)
                {
                    if (t.Title == "Золотая роскошь")
                    {
                        t.Price = 4299M;
                        t.Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        };
                    }
                    else if (t.Title == "Бохо шик")
                    {
                        t.Price = 3399M;
                        t.Prices = new TemplatePrices
                        {
                            En = 41.99M,
                            Ru = 3399M,
                            Hy = 15999M,
                            Ka = 109M
                        };
                    }
                    else if (t.Title == "Минимализм")
                    {
                        t.Price = 4299M;
                        t.Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        };
                    }
                    else if (t.Title == "Строгий корпоративный")
                    {
                        t.Price = 4299M;
                        t.Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        };
                    }
                    else if (t.Title == "Неоновая вечеринка")
                    {
                        t.Price = 4299M;
                        t.Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        };
                    }
                    else if (t.Title == "Magical Party" || t.Title == "Сказочный лес")
                    {
                        t.Price = 1555M;
                        t.Prices = new TemplatePrices
                        {
                            En = 19.99M,
                            Ru = 1555M,
                            Hy = 6999M,
                            Ka = 50M
                        };
                    }
                    else if (t.Title == "The Letter")
                    {
                        t.Price = 4299M;
                        t.Prices = new TemplatePrices
                        {
                            En = 53.49M,
                            Ru = 4299M,
                            Hy = 19999M,
                            Ka = 139M
                        };
                    }
                }

                await context.SaveChangesAsync();
            }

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