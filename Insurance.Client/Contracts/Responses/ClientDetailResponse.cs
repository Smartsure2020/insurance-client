using Insurance.Client.Models.Temp;
using Newtonsoft.Json;

namespace Insurance.Client.Contracts.Reponses;

public sealed class ClientDetailResponse
{
    public int Id { get; init; }
    public string ClientStatus { get; set; } = string.Empty;
    public string ClientType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string Cell { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Policy { get; set; } = "230525";
    public string BankName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string BranchCode { get; set; } = "230525";
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
}
