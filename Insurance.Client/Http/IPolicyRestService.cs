using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Refit;

namespace Insurance.Client.Http;

public interface IPolicyRestService
{
    [Get("/Policy/List/All")]
    Task<List<PolicyItemResponse>> PoliciesAsync([Query] PolicyListRequest request);

    [Get("/Policy/Personal/Policies")]
    Task<List<PersonalPolicyResponse>> PersonalPoliciesAsync([Query] PersonalPolicyRequest request);

    [Post("/Policy/Create")]
    Task<ApiResponse<string>> CreatePolicyAsync(CreatePolicyRequest request);

    [Post("/Policy/Create/Personal")]
    Task<ApiResponse<string>> CreatePersonalPolicyAsync(CreatePersonalPolicyRequest request);
}