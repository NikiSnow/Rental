
using EquipmentRental.Domain.Entities;

namespace EquipmentRental.ServiceHost.Security;

public interface ISessionManager
{
    string CreateSession(User user);
    SessionInfo? GetSession(string token);
    void RemoveSession(string token);
}
