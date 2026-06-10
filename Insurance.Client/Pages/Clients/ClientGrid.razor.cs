using Blazored.LocalStorage;
using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Http;
using Insurance.Client.Models.Temp;
using Insurance.Client.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.JSInterop;

namespace Insurance.Client.Pages.Clients;

[Authorize]
public sealed partial class ClientGrid
{
    [Inject] private IComponentService _componentService { get; set; }
    [Inject] private INavigator _navigator { get; set; }
    [Inject] private ITempRestService _http {  get; set; }
    [Inject] private IClientRestService _clientRestService {  get; set; }
    [Inject] private ILocalStorageService _localStorageService { get; set; }
    [Inject] private IJSRuntime _jsRuntime { get; set; }
    [Inject] private NavigationManager _navigationManager { get; set; }

    public List<AccountItemResponse> PersonalClients { get; set; } = [];
    public List<CompanyItemResponse> Companies { get; set; } = [];
    public ClientListRequest PersonalClientRequest { get; set; } = new();

    public List<ClientDetailResponse> Clients { get; set; } = new();
    public List<FormTempDto> Forms { get; set; } = new();

    public ClientDetailResponse SelectedClient { get; set; } = new();

    bool _modalState, _isLoading, _addSelectionState, _addModalState, _addCommercialModalState;
    private bool _showPersonal = true;

    private SelectedType OnSelectedType;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();
            await FetchDataAsync();
            ResetList();
            Forms.AddRange(InternalDb.FormCombinations);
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
        PersonalClients = await _clientRestService.GetPersonalClientsAsync(PersonalClientRequest);
        Companies = await _clientRestService.GetCommercialClientsAsync(PersonalClientRequest);
    }

    private void OnPersonalSelected()
    {
        _componentService.SwitchState(ref _addSelectionState);
        _componentService.SwitchState(ref _addModalState);
    }

    private void OnCommercialSelected()
    {
        _componentService.SwitchState(ref _addSelectionState);
        _componentService.SwitchState(ref _addCommercialModalState);
    }

    private async Task OnPersonalCreateCompleted()
    {
        _componentService.SwitchState(ref _addModalState);
        OnSelectedType = SelectedType.None;
        await FetchDataAsync();
    }

    private async Task OnCommercialCreateCompleted()
    {
        _componentService.SwitchState(ref _addCommercialModalState);
        OnSelectedType = SelectedType.None;
        await FetchDataAsync();
    }

    void OnClientSelected(AccountItemResponse client)
    {

    }

    void OnCommercialClientSelected(CompanyItemResponse client)
    {

    }

    void ResetList() 
    {
        Clients.Clear();
        Clients.AddRange(InternalDb.DbClients);
    }

    void ResetForms()
    {
        Forms.Clear();
        Forms.AddRange(InternalDb.FormCombinations);
    }

    private async Task OnSearch(string searchText)
    {
        PersonalClientRequest = new();
        PersonalClientRequest.SearchText = searchText;
        await FetchDataAsync();
        PersonalClientRequest.SearchText = null;
    }


    private async Task OnFilter(Filter filter)
    {
        PersonalClientRequest.ClientStatusId = filter switch
        {
            Filter.Prospect => 1,
            Filter.Client => 2,
            Filter.Cancelled => 3,
            _ => 0,
        };

        await FetchDataAsync();
    }

    async Task OnExport()
    {
        try
        {
            var fileResult = await _http.GetExport();
            await _jsRuntime.GenerateFile(fileResult.FileDownloadName, Convert.ToBase64String(fileResult.FileContents), fileResult.ContentType);
        }
        catch (Exception ex)
        {

        }
    }

    private async Task OnReset()
    {
        PersonalClientRequest = new();
        await FetchDataAsync();
    }

    enum Filter
    {
        None,
        Prospect,
        Client,
        Cancelled
    }

    enum SelectedType
    {
        None,
        Personal,
        Commercial
    }
}
