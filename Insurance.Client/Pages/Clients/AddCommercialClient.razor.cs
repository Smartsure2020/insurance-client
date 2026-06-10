using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Enums;
using Insurance.Client.Http;

namespace Insurance.Client.Pages.Clients;

public sealed partial class AddCommercialClient
{
    [Inject] public IClientRestService _clientRestService { get; set; }
    [Inject] public IInternalRestService _internalRestService { get; set; }

    [Parameter] public EventCallback OnSubmitComplete { get; set; }

    private List<DropdownResponse> Banks { get; set; } = new();
    private List<DropdownResponse> ClientStatuses { get; set; } = new();
    private CreateCommercialRequest Request { get; set; } = new();

    private string _selectedClient = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            var banksResult = _internalRestService.GetDropdownAsync(DropdownEnum.Bank);
            var clientResult = _internalRestService.GetDropdownAsync(DropdownEnum.ClientStatus);

            await Task.WhenAll(banksResult, clientResult);

            Banks = banksResult.Result;
            ClientStatuses = clientResult.Result;
        }
        catch (Exception e)
        {

        }
    }

    private void OnSelected((string id, string name) data)
    {
        Request.Owner = data.id;
        _selectedClient = data.name;
    }

    private void OnBankTypeSelected(int id)
    {
        Request.BankAccountType = id switch
        {
            1 => "Cheque",
            2 => "Savings"
        };
    }

    private void OnClientStatusSelected(int id)
        => Request.ClientStatusId = id;

    private async Task OnSubmit()
    {
        try
        {
            var response = await _clientRestService.CreateCommercialClientAsync(Request);

            if (!response.IsSuccessStatusCode)
            {
                return;
            }
        }
        catch (Exception e)
        {

        }
        finally
        {
            await OnSubmitComplete.InvokeAsync();
        }
    }
}