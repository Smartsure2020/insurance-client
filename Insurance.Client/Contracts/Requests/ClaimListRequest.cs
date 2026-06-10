using System.Text.Json.Serialization;

namespace Insurance.Client.Contracts.Requests;

public sealed class ClaimListRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string SearchText { get; set; }
}