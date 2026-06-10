namespace Insurance.Client.Contracts.Reponses;

public sealed class BusinessDetailResponse
{
    public string Insured { get; set; } = string.Empty;
    public string Insurer { get; set; } = string.Empty;
    public string IDNUmber { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string RiskAddress { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public List<string> ContactNumbers { get; set; } = new();
    public string BusinessType { get; set; } = string.Empty;
    public DateTime InceptionDate { get; set; }
    public decimal NetPremium { get; set; }
    public decimal SASRIA { get; set; }
    public decimal InsurerFee { get; set; }
    public decimal HRSFee { get; set; }
    public decimal TotalPremium { get; set; }
    public string Broker { get; set; } = string.Empty;
    public int BrokerPercentage { get; set; }
    public string AgentOne { get; set; } = string.Empty;
    public int AgentOnePercentage { get; set; }
    public string AgentTwo { get; set; } = string.Empty;
    public int AgentTwoPercentage { get; set; }
    public string AccountExec { get; set; } = string.Empty;
}
