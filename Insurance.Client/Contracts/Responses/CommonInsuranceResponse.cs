namespace Insurance.Client.Contracts.Reponses;

public sealed class CommonInsuranceResponse
{
    public int Id { get; set; }
    public bool IsPersonal { get; set; }
    public string Broker { get; set; } = string.Empty;
    public string AccountId { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public string Company { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int InsuranceTypeId { get; set; }
    public string InsuranceType { get; set; } = string.Empty;
    public int InsurancePeriodId { get; set; }
    public string InsurancePeriod { get; set; } = string.Empty;
    public DateTime EffectiveFrom { get; set; }
    public DateTime EffectiveTo { get; set; }
    public bool IsQuote { get; set; }
    public string Insurer { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public decimal Premium { get; set; }
    public decimal NetPremium { get; set; }
    public decimal Sasria { get; set; }
    public decimal Assist { get; set; }
    public decimal VAPS { get; set; }
    public decimal Fees { get; set; }
    public decimal Total => Premium + NetPremium + Assist + Sasria + Fees;
}