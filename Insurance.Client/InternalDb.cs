using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Models.Temp;

namespace Insurance.Client;

public static class InternalDb
{
    public static Dictionary<string, SelectionDbType> FormsSelected { get; set; } = new();
    public static Dictionary<string, List<FormTempDto>> AllSelectedForms { get; set; } = new();

    public static List<UserDetailResponse> DbUsers { get; set; } = new()
    {
        new UserDetailResponse()
        {
            Id = 1,
            UserType = "Broker",
            Email = "ricardo@ojave.com",
            Name = "Anasti Criticos",
            Cell = "0728265107",
            IdNumber = "9109155204084"
        }
    };

    public static List<ClientDetailResponse> DbClients { get; set; } = new()
    {
        new ClientDetailResponse()
        {
            Id = 1,
            ClientType = "Personal",
            ClientStatus = "Client",
            Name = "Ricardo Marinho",
            BankName = "FNB",
            AccountNumber = "432665455",
            AccountType = "Cheque",
            BranchCode = "",
            Email = "ricardo@ojave.com",
            BranchName = "Meyersdal",
            Company = "Ojave",
            Cell = "0728265107",
            IdNumber = "9109155204084",
            DateOfBirth = "15-09-1991",
        },
        new ClientDetailResponse()
        {
            Id = 2,
            ClientType = "Personal",
            ClientStatus = "Prospect",
            Name = "Nadia Criticos",
            BankName = "FNB",
            AccountNumber = "432665455",
            AccountType = "Cheque",
            BranchCode = "",
            Email = "nadia.criticos@gmail.com",
            BranchName = "Meyersdal",
            Company = "SovTech",
            Cell = "0728265107",
            IdNumber = "9109155204084",
            DateOfBirth = "17-08-1995",
        },
        new ClientDetailResponse()
        {
            Id = 3,
            ClientType = "Personal",
            ClientStatus = "Prospect",
            Name = "Brandon Van Heerdan",
            BankName = "FNB",
            AccountNumber = "432665455",
            AccountType = "Cheque",
            BranchCode = "",
            Email = "bvh@gmail.com",
            BranchName = "Meyersdal",
            Company = "SovTech",
            Cell = "0728265107",
            IdNumber = "9109155204084",
            DateOfBirth = "07-11-1988",
        }
    };

    public static List<FormTempDto> FormCombinations { get; set; } = new()
    {
        new FormTempDto() { Id = 5, Description = "Admin Fee" },
        new FormTempDto() { Id = 3, Description = "Broker Appointment" },
        new FormTempDto() { Id = 4, Description = "Broker Authorization" },
        new FormTempDto() { Id = 7, Description = "Disclosure" },
        new FormTempDto() { Id = 6, Description = "New Business Checklist" },
        new FormTempDto() { Id = 1, Description = "SmartSure Debit Order" },
        new FormTempDto() { Id = 2, Description = "Stratys Debit Order" },
    };
}
