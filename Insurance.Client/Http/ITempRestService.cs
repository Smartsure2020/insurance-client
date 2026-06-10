using Ojave.Core.Http;
using Refit;

namespace Insurance.Client.Http;

public interface ITempRestService
{
    [Get("/Temp/Mail")]
    Task<ApiResponse<string>> SendMail(string key);

    [Get("/Temp/Excel")]
    Task<HttpFileResult> GetExport();
}
