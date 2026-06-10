namespace Insurance.Client.Contracts.Reponses;

public sealed class ClaimItemResponse
{
    public int Id { get; set; }
    public string AccountId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int ClaimTypeId { get; set; }
    public string ClaimType { get; set; } = string.Empty;
    public int ClaimStatusId { get; set; }
    public string ClaimStatus { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ClaimNumber { get; set; } = string.Empty;
    public decimal Estimate { get; set; }
    public DateTime EffectiveDate { get; set; }
    public bool Active { get; set; }
}