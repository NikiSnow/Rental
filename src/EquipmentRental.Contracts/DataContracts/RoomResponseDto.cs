
using System.Runtime.Serialization;

namespace EquipmentRental.Contracts.DataContracts;

[DataContract(Namespace = ContractNamespaces.Data)]
public class RoomResponseDto
{
    [DataMember(Order = 1)]
    public bool Success { get; set; }

    [DataMember(Order = 2)]
    public string Message { get; set; } = string.Empty;

    [DataMember(Order = 3, EmitDefaultValue = false)]
    public RoomDto? Room { get; set; }
}
