using Insurance.Client.Contracts.Requests;
using Refit;

namespace Insurance.Client.Http;

public interface IDocumentRestService
{
    [Post("/Document/Signature/Save")]
    Task<ApiResponse<string>> SaveSignatureAsync(SignatureRequest request);

    [Post("/Document/Signature/Remove")]
    Task<ApiResponse<string>> RemoveSignatureAsync(string accountId);
}