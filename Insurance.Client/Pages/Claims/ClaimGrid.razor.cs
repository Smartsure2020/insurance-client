using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Http;
using Insurance.Client.Services;

namespace Insurance.Client.Pages.Claims;

public sealed partial class ClaimGrid
{
    [Inject] private IClaimRestService _claimRestService { get; set; }
    [Inject] private IComponentService _componentService { get; set; }
    [Inject] private NavigationManager _navigationManager { get; set; }

    private ClaimListRequest Request { get; set; } = new();
    private List<ClaimItemResponse> Claims { get; set; } = [];

    protected override async Task OnInitializedAsync()
    {
        try
        {
            await FetchDataAsync();
        }
        catch (Exception e)
        {

        }
        finally
        {

        }
    }

    private async Task FetchDataAsync()
    {
        Claims = await _claimRestService.AllClaimsAsync(Request);
    }

    private async Task OnSearch(string searchText)
    {
        Request = new();
        Request.SearchText = searchText;
        await FetchDataAsync();
    }

    private async Task OnReset()
    {
        Request = new();
        await FetchDataAsync();
    }
}