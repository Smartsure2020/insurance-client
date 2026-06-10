using System.Text.Json.Serialization;

namespace Insurance.Client.Contracts.Requests;

public sealed class ClientListRequest
{
    public int AccountTypeId { get; set; }
    public int ClientTypeId { get; set; }
    public int ClientStatusId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string SearchText { get; set; }
}