using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Http;
using Insurance.Client.Services;

namespace Insurance.Client.Pages.Policies;

public sealed partial class PolicyGrid
{
    [Inject] public IPolicyRestService _policyRestService { get; set; }
    [Inject] private IInsuranceRestService _insuranceRestService { get; set; }
    [Inject] public IComponentService _componentService { get; set; }

    private List<CommonInsuranceResponse> Policies { get; set; } = [];
    private PolicyListRequest Request { get; set; } = new();
    private CreatePolicyRequest CreateRequest { get; set; } = new();

    bool _modalState, _addModalState;
    private string _selectedClient = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();

            await FetchDataAsync();
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task FetchDataAsync()
    {
        Policies = await _insuranceRestService.PoliciesAsync(Request);
    }

    private void OnSelected((string id, string name) data)
    {
        CreateRequest.AccountId = data.id;
        _selectedClient = data.name;
    }

    private async Task OnSearch(string searchText)
    {
        Request = new();
        Request.SearchText = searchText;
        await FetchDataAsync();
        Request.SearchText = null;
    }

    private async Task OnReset()
    {
        Request = new();
        await FetchDataAsync();
    }

    private async Task OnCreate()
    {
        try
        {
            var resposne = await _policyRestService.CreatePolicyAsync(CreateRequest);

            if (!resposne.IsSuccessStatusCode)
            {
                return;
            }

            await FetchDataAsync();
            _componentService.SwitchState(ref _addModalState);
        }
        catch (Exception e)
        {

        }
    }
}