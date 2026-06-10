using Insurance.Client.Contracts.Reponses;
using Refit;

namespace Insurance.Client.Http;

public interface IBrokerRestService
{
    [Get("/Broker/List")]
    Task<List<AccountItemResponse>> GetBrokersAsync();
}