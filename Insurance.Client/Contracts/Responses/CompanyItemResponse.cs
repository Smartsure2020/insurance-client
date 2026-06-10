namespace Insurance.Client.Contracts.Reponses;

public sealed class CompanyItemResponse
{
    public int Id { get; set; }
    public int ClientStatusId { get; set; }
    public string ClientStatus { get; set; } = string.Empty;
    public int ClientReferralStatusId { get; set; }
    public string ClientReferralStatus { get; set; } = string.Empty;
    public string Referrer { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BrokerId { get; set; } = string.Empty;
    public string Broker { get; set; } = string.Empty;
    public string Bank { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public string BankAccountType { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public string RegNo { get; set; } = string.Empty;
    public string VatNo { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Cell { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AddressOne { get; set; } = string.Empty;
    public string AddressTwo { get; set; } = string.Empty;
    public string AddressThree { get; set; } = string.Empty;
}