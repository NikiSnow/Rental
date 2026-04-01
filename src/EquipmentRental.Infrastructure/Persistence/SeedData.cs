
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using EquipmentRental.Contracts.Enums;
using EquipmentRental.Domain.Entities;
using EquipmentRental.Domain.Security;

namespace EquipmentRental.Infrastructure.Persistence;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext dbContext, ILogger? logger = null, CancellationToken cancellationToken = default)
    {
        if (!await dbContext.Users.AnyAsync(cancellationToken))
        {
            dbContext.Users.AddRange(
                new User
                {
                    DisplayName = "System Administrator",
                    Email = "admin@room-booking.local",
                    PasswordHash = PasswordHasher.HashPassword("Admin123!"),
                    Role = UserRole.Admin,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new User
                {
                    DisplayName = "Regular Employee",
                    Email = "employee@room-booking.local",
                    PasswordHash = PasswordHasher.HashPassword("Employee123!"),
                    Role = UserRole.Employee,
                    CreatedAtUtc = DateTime.UtcNow
                });

            await dbContext.SaveChangesAsync(cancellationToken);
            logger?.LogInformation("Тестовые пользователи добавлены.");
        }

        if (!await dbContext.Rooms.AnyAsync(cancellationToken))
        {            dbContext.Rooms.AddRange(
                new Room
                {
                    Name = "Ноутбук Dell 14"",
                    Location = "Склад IT, стеллаж 3",
                    Capacity = 3,
                    HasProjector = true,
                    HasWhiteboard = true,
                    Description = "Выдача на встречи и командировки.",
                    CreatedAtUtc = DateTime.UtcNow
                },
                new Room
                {
                    Name = "Проектор Epson",
                    Location = "Склад IT, стеллаж 1",
                    Capacity = 2,
                    HasProjector = true,
                    HasWhiteboard = false,
                    Description = "Проектор для презентаций.",
                    CreatedAtUtc = DateTime.UtcNow
                });
await dbContext.SaveChangesAsync(cancellationToken);
            logger?.LogInformation("Тестовые комнаты добавлены.");
        }
    }
}
