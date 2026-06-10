namespace Insurance.Client.Contracts.Requests;

public sealed class CreateCommercialQuoteInsurance
{
    public int CompanyId { get; set; }
    public int InsuranceTypeId { get; set; }
    public int InsurancePeriodId { get; set; }
    public bool IsQuote { get; set; }
    public string Insurer { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public decimal? Premium { get; set; }
    public decimal? NetPremium { get; set; }
    public decimal? Sasria { get; set; }
    public decimal? Assist { get; set; }
    public decimal? VAPS { get; set; }
    public decimal? Fees { get; set; }
    public decimal? Total => Premium + NetPremium + Sasria + Assist + VAPS + Fees;
}