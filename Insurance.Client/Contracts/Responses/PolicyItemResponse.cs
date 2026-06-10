namespace Insurance.Client.Contracts.Reponses;

public sealed class PolicyItemResponse
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime EffectiveDate { get; set; }
}