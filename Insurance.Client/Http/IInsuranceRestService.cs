using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Refit;

namespace Insurance.Client.Http;

public interface IInsuranceRestService
{
    [Get("/Insurance/Personal/Insurance")]
    Task<List<PersonalInsuranceResponse?>> PersonalPoliciesAsync([Query] PersonalInsuranceRequest request);

    [Get("/Insurance/Commercial/Insurance")]
    Task<List<CommonInsuranceResponse?>> CommercialPoliciesAsync(int companyId);

    [Get("/Insurance/Personal/History")]
    Task<List<PersonalInsuranceResponse>> HistoricPoliciesAsync(string accountId);

    [Get("/Insurance/Commercial/History")]
    Task<List<CommonInsuranceResponse>> HistoricCommercialPoliciesAsync(int companyId);

    [Get("/Insurance/Policies")]
    Task<List<CommonInsuranceResponse>> PoliciesAsync([Query] PolicyListRequest request);

    [Post("/Insurance/Personal/Create")]
    Task<ApiResponse<string>> CreatePersonalAsync(CreatePersonalQuotedInsurance request);

    [Post("/Insurance/Commercial/Create")]
    Task<ApiResponse<string>> CreateCommercialAsync(CreateCommercialQuoteInsurance request);
}