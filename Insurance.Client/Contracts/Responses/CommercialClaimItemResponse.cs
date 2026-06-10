namespace Insurance.Client.Contracts.Reponses;

public sealed class CommercialClaimItemResponse
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Company { get; set; } = string.Empty;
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