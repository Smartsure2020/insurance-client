using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Refit;

namespace Insurance.Client.Http;

public interface IClaimRestService
{
    [Get("/Claim/Personal/Claims")]
    Task<List<PersonalClaimItemResponse>> PersonalClaimsAsync([Query] PersonalClaimListRequest request);

    [Get("/Claim/Commercial/Claims")]
    Task<List<CommercialClaimItemResponse>> CommercialClaimsAsync(int companyId);

    [Get("/Claim/List/All")]
    Task<List<ClaimItemResponse>> AllClaimsAsync([Query] ClaimListRequest request);

    [Post("/Claim/Create/Personal")]
    Task<ApiResponse<string>> CreatePersonalClaim(CreatePersonalClaimRequest request);
}