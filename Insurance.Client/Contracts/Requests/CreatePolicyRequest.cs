namespace Insurance.Client.Contracts.Requests;

public sealed class CreatePolicyRequest
{
    public string AccountId { get; set; }
    public int CompanyId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime? EffectiveDate { get; set; }
}