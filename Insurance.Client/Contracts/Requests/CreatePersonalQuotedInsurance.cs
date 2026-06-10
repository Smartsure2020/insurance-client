using System.Text.Json.Serialization;

namespace Insurance.Client.Contracts.Requests;

public sealed class CreatePersonalQuotedInsurance
{
    public string AccountId { get; set; } = string.Empty;
    public int InsuranceTypeId { get; set; }
    public int InsurancePeriodId { get; set; }
    public bool IsQuote { get; set; }
    public string Insurer { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? Premium { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? NetPremium { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? Sasria { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? Assist { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? VAPS { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? Fees { get; set; }
    public decimal? Total => Premium + NetPremium + Sasria + Fees + Assist;
}