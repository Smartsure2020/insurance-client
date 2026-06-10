using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Enums;
using Refit;

namespace Insurance.Client.Http;

public interface IInternalRestService
{
    [Get("/Internal/Dropdowns")]
    Task<List<DropdownResponse>> GetDropdownAsync(DropdownEnum type);
}