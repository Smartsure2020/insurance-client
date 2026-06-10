using Insurance.Client.Contracts.Reponses;

namespace Insurance.Client.Models.Temp;

public sealed class SelectionDbType
{
    public ClientDetailResponse Client { get; set; } = new();
}
