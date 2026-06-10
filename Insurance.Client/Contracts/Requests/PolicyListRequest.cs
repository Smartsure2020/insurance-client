using System.Text.Json.Serialization;

namespace Insurance.Client.Contracts.Requests;

public sealed class PolicyListRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string SearchText { get; set; }
}