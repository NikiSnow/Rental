using CoreWCF.Configuration;
using Microsoft.EntityFrameworkCore;
using EquipmentRental.Application.Services;
using EquipmentRental.Domain.Interfaces;
using EquipmentRental.Infrastructure.Persistence;
using EquipmentRental.Infrastructure.Repositories;
using EquipmentRental.ServiceHost.Security;
using EquipmentRental.ServiceHost.Services;

namespace EquipmentRental.ServiceHost.Extensions;

public static class ServiceRegistrationExtensions
{
    public static IServiceCollection AddEquipmentRentalServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? "Data Source=room_booking.db";

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();

        services.AddScoped<AuthAppService>();
        services.AddScoped<RoomAppService>();
        services.AddScoped<BookingAppService>();

        services.AddSingleton<ISessionManager, InMemorySessionManager>();

        services.AddScoped<AuthService>();
        services.AddScoped<RoomService>();
        services.AddScoped<BookingService>();

        services.AddServiceModelServices();
        services.AddServiceModelMetadata();

        return services;
    }
}
