using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace EventHub.DAL.Data
{
    public static class DbInitializer
    {
        /// <summary>
        /// Hash a plain-text password using BCrypt (same as AuthService)
        /// </summary>
        private static string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password);
        public static async Task SeedDatabaseAsync(AppDbContext context)
        {
            try
            {
                // Ensure database is created
                await context.Database.EnsureCreatedAsync();

                // Only seed if empty
                if (await context.Users.AnyAsync())
                {
                    Console.WriteLine("--> Database already seeded.");
                    return;
                }

                Console.WriteLine("--> Starting database seeding...");

                // ═══════════════════════════════════════════════════════════════
                // 1. CREATE USERS (5 users: 1 Admin, 2 Organizers, 2 Participants)
                // ═══════════════════════════════════════════════════════════════
                var admin = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    FirstName = "Ahmed",
                    LastName = "Admin",
                    Email = "admin@eventhub.com",
                    Password = HashPassword("Admin@123456"),
                    PhoneNumber = "+201001234567",
                    ApplyAs = UserRole.Admin,
                    Status = AccountStatus.Approved
                };

                var organizer1 = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    FirstName = "Fatima",
                    LastName = "Organizer",
                    Email = "fatima.organizer@eventhub.com",
                    Password = HashPassword("Organizer@123"),
                    PhoneNumber = "+201012345678",
                    ApplyAs = UserRole.EventOrganizer,
                    Status = AccountStatus.Approved
                };

                var organizer2 = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    FirstName = "Mohamed",
                    LastName = "EventPlanner",
                    Email = "mohamed.planner@eventhub.com",
                    Password = HashPassword("Planner@12345"),
                    PhoneNumber = "+201023456789",
                    ApplyAs = UserRole.EventOrganizer,
                    Status = AccountStatus.Approved
                };

                var participant1 = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    FirstName = "Sara",
                    LastName = "Guest",
                    Email = "sara.guest@eventhub.com",
                    Password = HashPassword("Guest@123456"),
                    PhoneNumber = "+201034567890",
                    ApplyAs = UserRole.Participant,
                    Status = AccountStatus.Approved
                };

                var participant2 = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    FirstName = "Karim",
                    LastName = "Attendee",
                    Email = "karim.attendee@eventhub.com",
                    Password = HashPassword("Attendee@1234"),
                    PhoneNumber = "+201045678901",
                    ApplyAs = UserRole.Participant,
                    Status = AccountStatus.Approved
                };

                var users = new[] { admin, organizer1, organizer2, participant1, participant2 };
                await context.Users.AddRangeAsync(users);
                await context.SaveChangesAsync();
                Console.WriteLine("--> ✓ 5 Users created successfully");

                // ═══════════════════════════════════════════════════════════════
                // 2. CREATE CATEGORIES (5 categories)
                // ═══════════════════════════════════════════════════════════════
                var categories = new[]
                {
                    new Category { Id = Guid.NewGuid().ToString(), Name = "Technology" },
                    new Category { Id = Guid.NewGuid().ToString(), Name = "Music" },
                    new Category { Id = Guid.NewGuid().ToString(), Name = "Sports" },
                    new Category { Id = Guid.NewGuid().ToString(), Name = "Business" },
                    new Category { Id = Guid.NewGuid().ToString(), Name = "Entertainment" }
                };
                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
                Console.WriteLine("--> ✓ 5 Categories created successfully");

                // ═══════════════════════════════════════════════════════════════
                // 3. CREATE EVENTS (5 events organized by the 2 organizers)
                // ═══════════════════════════════════════════════════════════════
                var events = new[]
                {
                    new Event
                    {
                        Id = Guid.NewGuid().ToString(),
                        OrganizerId = organizer1.Id,
                        CategoryId = categories[0].Id,
                        Title = "Web Development Summit 2026",
                        Description = "Learn the latest trends in web development from industry experts. Join us for keynotes, workshops, and networking sessions.",
                        Venue = "Cairo Convention Center, Cairo",
                        EventDate = DateTime.UtcNow.AddDays(30),
                        Image = "https://via.placeholder.com/400x300?text=Web+Dev+Summit",
                        Status = EventStatus.Approved,
                        Price = 500.00m,
                        TotalTickets = 100,
                        AvailableTickets = 95
                    },
                    new Event
                    {
                        Id = Guid.NewGuid().ToString(),
                        OrganizerId = organizer1.Id,
                        CategoryId = categories[1].Id,
                        Title = "Jazz Night Live",
                        Description = "An evening of smooth jazz performances featuring renowned local and international musicians.",
                        Venue = "Nile Hilton Ballroom, Cairo",
                        EventDate = DateTime.UtcNow.AddDays(15),
                        Image = "https://via.placeholder.com/400x300?text=Jazz+Night",
                        Status = EventStatus.Approved,
                        Price = 150.00m,
                        TotalTickets = 200,
                        AvailableTickets = 180
                    },
                    new Event
                    {
                        Id = Guid.NewGuid().ToString(),
                        OrganizerId = organizer2.Id,
                        CategoryId = categories[2].Id,
                        Title = "Football Championship Finals",
                        Description = "Watch the final match of the Regional Football Championship between the top two teams.",
                        Venue = "Borg El Arab Stadium, Alexandria",
                        EventDate = DateTime.UtcNow.AddDays(45),
                        Image = "https://via.placeholder.com/400x300?text=Football+Finals",
                        Status = EventStatus.Approved,
                        Price = 75.00m,
                        TotalTickets = 500,
                        AvailableTickets = 380
                    },
                    new Event
                    {
                        Id = Guid.NewGuid().ToString(),
                        OrganizerId = organizer2.Id,
                        CategoryId = categories[3].Id,
                        Title = "Business Growth Workshop",
                        Description = "A comprehensive workshop on scaling your business, led by successful entrepreneurs and business consultants.",
                        Venue = "Hilton Garden Inn, New Cairo",
                        EventDate = DateTime.UtcNow.AddDays(20),
                        Image = "https://via.placeholder.com/400x300?text=Business+Workshop",
                        Status = EventStatus.Approved,
                        Price = 300.00m,
                        TotalTickets = 80,
                        AvailableTickets = 60
                    },
                    new Event
                    {
                        Id = Guid.NewGuid().ToString(),
                        OrganizerId = organizer1.Id,
                        CategoryId = categories[4].Id,
                        Title = "Comedy Show Extravaganza",
                        Description = "A hilarious evening with the best stand-up comedians from Egypt and the Middle East.",
                        Venue = "AUC New Cairo",
                        EventDate = DateTime.UtcNow.AddDays(25),
                        Image = "https://via.placeholder.com/400x300?text=Comedy+Show",
                        Status = EventStatus.Approved,
                        Price = 200.00m,
                        TotalTickets = 150,
                        AvailableTickets = 120
                    }
                };
                await context.Events.AddRangeAsync(events);
                await context.SaveChangesAsync();
                Console.WriteLine("--> ✓ 5 Events created successfully");

                // ═══════════════════════════════════════════════════════════════
                // 4. CREATE TICKETS (5 tickets from participants to events)
                // ═══════════════════════════════════════════════════════════════
                var tickets = new[]
                {
                    new Ticket
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant1.Id,
                        EventId = events[0].Id,
                        QrCode = GenerateUniqueQRCode(),
                        PurchasedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    new Ticket
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant2.Id,
                        EventId = events[0].Id,
                        QrCode = GenerateUniqueQRCode(),
                        PurchasedAt = DateTime.UtcNow.AddDays(-3)
                    },
                    new Ticket
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant1.Id,
                        EventId = events[1].Id,
                        QrCode = GenerateUniqueQRCode(),
                        PurchasedAt = DateTime.UtcNow.AddDays(-7)
                    },
                    new Ticket
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant2.Id,
                        EventId = events[2].Id,
                        QrCode = GenerateUniqueQRCode(),
                        PurchasedAt = DateTime.UtcNow.AddDays(-10)
                    },
                    new Ticket
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant1.Id,
                        EventId = events[3].Id,
                        QrCode = GenerateUniqueQRCode(),
                        PurchasedAt = DateTime.UtcNow.AddDays(-2)
                    }
                };
                await context.Tickets.AddRangeAsync(tickets);
                await context.SaveChangesAsync();
                Console.WriteLine("--> ✓ 5 Tickets created successfully");

                // ═══════════════════════════════════════════════════════════════
                // 5. CREATE ORDERS (5 orders linked to tickets)
                // ═══════════════════════════════════════════════════════════════
                var orders = new[]
                {
                    new Order
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant1.Id,
                        EventId = events[0].Id,
                        TotalPrice = events[0].Price,
                        Tickets = new List<Ticket> { tickets[0] }
                    },
                    new Order
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant2.Id,
                        EventId = events[0].Id,
                        TotalPrice = events[0].Price,
                        Tickets = new List<Ticket> { tickets[1] }
                    },
                    new Order
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant1.Id,
                        EventId = events[1].Id,
                        TotalPrice = events[1].Price,
                        Tickets = new List<Ticket> { tickets[2] }
                    },
                    new Order
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant2.Id,
                        EventId = events[2].Id,
                        TotalPrice = events[2].Price,
                        Tickets = new List<Ticket> { tickets[3] }
                    },
                    new Order
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantId = participant1.Id,
                        EventId = events[3].Id,
                        TotalPrice = events[3].Price,
                        Tickets = new List<Ticket> { tickets[4] }
                    }
                };

                // Update tickets with order references and fix property names
                tickets[0].OrderId = orders[0].Id;
                tickets[1].OrderId = orders[1].Id;
                tickets[2].OrderId = orders[2].Id;
                tickets[3].OrderId = orders[3].Id;
                tickets[4].OrderId = orders[4].Id;

                await context.Orders.AddRangeAsync(orders);
                await context.SaveChangesAsync();
                Console.WriteLine("--> ✓ 5 Orders created successfully");

                // ═══════════════════════════════════════════════════════════════
                // 6. CREATE REVIEWS (5 reviews)
                // ═══════════════════════════════════════════════════════════════
                var reviews = new[]
                {
                    new Review
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = participant1.Id,
                        EventId = events[0].Id,
                        Rating = 5,
                        Comment = "Excellent event! Very well organized and great content. Highly recommended!",
                        CreatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    new Review
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = participant2.Id,
                        EventId = events[0].Id,
                        Rating = 4,
                        Comment = "Great speakers and networking opportunities. Could have had better food options.",
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    },
                    new Review
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = participant1.Id,
                        EventId = events[1].Id,
                        Rating = 5,
                        Comment = "Amazing performances! The musicians were fantastic. Best jazz night ever!",
                        CreatedAt = DateTime.UtcNow.AddDays(-3)
                    },
                    new Review
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = participant2.Id,
                        EventId = events[2].Id,
                        Rating = 3,
                        Comment = "Good event overall, but the venue logistics could be improved.",
                        CreatedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    new Review
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = participant1.Id,
                        EventId = events[3].Id,
                        Rating = 4,
                        Comment = "Very informative workshop. Took away valuable insights for my business.",
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                };
                await context.Reviews.AddRangeAsync(reviews);
                await context.SaveChangesAsync();
                Console.WriteLine("--> ✓ 5 Reviews created successfully");

                // ═══════════════════════════════════════════════════════════════
                // 7. CREATE FAVORITES (bonus: add some favorited events)
                // ═══════════════════════════════════════════════════════════════
                var favorites = new[]
                {
                    new Favorite
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = participant1.Id,
                        EventId = events[1].Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-20)
                    },
                    new Favorite
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = participant2.Id,
                        EventId = events[0].Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-15)
                    },
                    new Favorite
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = participant1.Id,
                        EventId = events[4].Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-10)
                    }
                };
                await context.Favorites.AddRangeAsync(favorites);
                await context.SaveChangesAsync();
                Console.WriteLine("--> ✓ 3 Favorites created successfully");

                Console.WriteLine("--> ✓ DATABASE SEEDING COMPLETED SUCCESSFULLY!");
                Console.WriteLine($"   - {users.Length} Users created");
                Console.WriteLine($"   - {categories.Length} Categories created");
                Console.WriteLine($"   - {events.Length} Events created");
                Console.WriteLine($"   - {tickets.Length} Tickets created");
                Console.WriteLine($"   - {orders.Length} Orders created");
                Console.WriteLine($"   - {reviews.Length} Reviews created");
                Console.WriteLine($"   - {favorites.Length} Favorites created");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> ERROR during seeding: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Generates a unique QR code for tickets
        /// </summary>
        private static string GenerateUniqueQRCode()
        {
            return $"QR_{Guid.NewGuid().ToString().Substring(0, 12).ToUpper()}_{DateTime.UtcNow.Ticks}";
        }
    }
}
