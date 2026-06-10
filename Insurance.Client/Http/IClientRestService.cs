using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Refit;

namespace Insurance.Client.Http;

public interface IClientRestService
{
    [Get("/Client/One")]
    Task<AccountItemResponse> GetPersonalClientsAsync([Query] string id);

    [Get("/Client/Commercial/One")]
    Task<CompanyItemResponse> GetOneCommercialAsync(int companyId);

    [Get("/Client/List/Personal")]
    Task<List<AccountItemResponse>> GetPersonalClientsAsync([Query] ClientListRequest request);

    [Get("/Client/List/Commercial")]
    Task<List<CompanyItemResponse>> GetCommercialClientsAsync([Query] ClientListRequest request);

    [Post("/Client/Create/Personal")]
    Task<ApiResponse<string>> CreatePersonalClientAsync(CreateAccountRequest request);

    [Post("/Client/Update/Personal")]
    Task<ApiResponse<string>> UpdatePersonalClientAsync(UpdatePersonalAccountRequest request);

    [Post("/Client/Update/Commercial")]
    Task<ApiResponse<string>> UpdateCommercialClientAsync(UpdateCommercialClientRequest request);

    [Post("/Client/Create/Commercial")]
    Task<ApiResponse<string>> CreateCommercialClientAsync(CreateCommercialRequest request);
}