namespace Insurance.Client.Contracts.Reponses;

public sealed class AccountItemResponse
{
    public string Id { get; set; }
    public int AccountTypeId { get; set; }
    public string AccountType { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public int ClientTypeId { get; set; }
    public string ClientType { get; set; } = string.Empty;
    public string Referrer { get; set; }= string.Empty;
    public string Insurer { get; set; }= string.Empty;
    public int ClientReferralStatusId { get; set; }
    public string ClientReferralStatus { get; set; } = string.Empty;
    public int ClientStatusId { get; set; }
    public string ClientStatus { get; set; } = string.Empty;
    public string BrokerId { get; set; } = string.Empty;
    public string Broker { get; set; } = string.Empty;
    public string Bank { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public string BankAccountType { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public string Cell { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string AddressOne { get; set; } = string.Empty;
    public string AddressTwo { get; set; } = string.Empty;
    public string AddressThree { get; set; } = string.Empty;
    public string Signature { get; set; } = string.Empty;
    public string SignatureContentType { get; set; } = string.Empty;
    public int SignatureHeight { get; set; }
    public int SignatureWidth { get; set; }
    public string SignatureInitial { get; set; } = string.Empty;
    public string SignatureInitialContentType { get; set; } = string.Empty;
    public int InitialHeight { get; set; }
    public int InitialWidth { get; set; }
    public int CDPPoints { get; set; }
    public bool UnderSupervision { get; set; }
    public CompanyItemResponse Company { get; set; } = new();
}