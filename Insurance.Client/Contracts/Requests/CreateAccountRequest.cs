namespace Insurance.Client.Contracts.Requests;

public sealed class CreateAccountRequest
{
    public int CompanyId { get; set; } = 1;
    public string BrokerId { get; set; } = string.Empty;
    public int ClientStatusId { get; set; }
    public int ClientReferralStatusId { get; set; }
    public string Referrer { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string Bank { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public string BankAccountType { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public string Cell { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; } = DateTime.Now;
    public string AddressOne { get; set; } = string.Empty;
    public string AddressTwo { get; set; } = string.Empty;
    public string AddressThree { get; set; } = string.Empty;
    public int CDPPoints { get; set; }
    public bool UnderSupervision { get; set; }

    public CreateInsuranceRequest CurrentInsurance { get; set; } = new();
    public CreateInsuranceRequest QuotedInsurance { get; set; } = new();
}