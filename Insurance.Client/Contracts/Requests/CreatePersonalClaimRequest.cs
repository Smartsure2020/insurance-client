namespace Insurance.Client.Contracts.Requests;

public sealed class CreatePersonalClaimRequest
{
    public string AccountId { get; set; }
    public int PersonalClaimTypeId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ClaimNumber { get; set; } = string.Empty;
    public decimal? Estimate { get; set; }
    public DateTime? EffectiveDate { get; set; }
}