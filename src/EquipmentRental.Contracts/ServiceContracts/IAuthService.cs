
using System.ServiceModel;
using EquipmentRental.Contracts.DataContracts;

namespace EquipmentRental.Contracts.ServiceContracts;

[ServiceContract(Name = "AuthService", Namespace = ContractNamespaces.Services)]
public interface IAuthService
{
    [OperationContract]
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);

    [OperationContract]
    Task<OperationResultDto> LogoutAsync(string sessionToken);
}
