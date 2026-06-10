using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Enums;
using Insurance.Client.Http;
using Microsoft.JSInterop;

namespace Insurance.Client.Pages.Clients;

public sealed partial class UpdateCommercialClientWizard
{
    [Inject] private IJSRuntime JSRuntime { get; set; }
    [Inject] private IInternalRestService _internalRestService { get; set; }
    [Inject] private IBrokerRestService _brokerRestService { get; set; }
    [Inject] private IClientRestService _clientRestService { get; set; }

    [Parameter] public CompanyItemResponse CompanyDetails { get; set; } = new();
    [Parameter] public EventCallback OnSubmitComplete { get; set; }
    [Parameter] public EventCallback<bool> OnCancel { get; set; }

    private List<AccountItemResponse> Brokers { get; set; } = [];
    private List<DropdownResponse> ReferralStatuses { get; set; } = [];
    private List<DropdownResponse> CommercialInsuranceTypes { get; set; } = [];
    private List<DropdownResponse> InsurancePeriods { get; set; } = [];
    private UpdateCommercialClientRequest Request { get; set; } = new();

    string dropdownWidth = "250px";
    string fontSize = "15px";


    protected override async Task OnInitializedAsync()
    {
        try
        {
            var brokerTask = _brokerRestService.GetBrokersAsync();
            var referralStatusTask = _internalRestService.GetDropdownAsync(DropdownEnum.ReferralStatuses);
            var periodTask = _internalRestService.GetDropdownAsync(DropdownEnum.InsurancePeriods);
            var insuranceTypeTask = _internalRestService.GetDropdownAsync(DropdownEnum.CommercialInsuranceTypes);

            await Task.WhenAll(referralStatusTask, periodTask, insuranceTypeTask, brokerTask);

            ReferralStatuses = referralStatusTask.Result;
            CommercialInsuranceTypes = insuranceTypeTask.Result;
            InsurancePeriods = periodTask.Result;
            Brokers = brokerTask.Result;

            Console.WriteLine(CompanyDetails.BrokerId);

            Request.Description = CompanyDetails.Description;
            Request.CompanyId = CompanyDetails.Id;
            Request.BrokerId = CompanyDetails.BrokerId;
            Request.Referrer = CompanyDetails.Referrer;
            Request.ClientReferralStatusId = CompanyDetails.ClientReferralStatusId;
            Request.ClientStatusId = CompanyDetails.ClientStatusId;
            Request.Bank = CompanyDetails.Bank;
            Request.BankAccountType = CompanyDetails.BankAccountType;
            Request.BankAccountNumber = CompanyDetails.BankAccountNumber;
            Request.BranchCode = CompanyDetails.BranchCode;
            Request.BranchName = CompanyDetails.BranchName;
            Request.Cell = CompanyDetails.Cell;
            Request.Email = CompanyDetails.Email;
            Request.AddressOne = CompanyDetails.AddressOne;
            Request.AddressThree = CompanyDetails.AddressThree;
            Request.AddressTwo = CompanyDetails.AddressTwo;
            Request.RegNo = CompanyDetails.RegNo;
            Request.VatNo = CompanyDetails.VatNo;
            Request.ContactPerson = CompanyDetails.ContactPerson;
        }
        catch (Exception e)
        {

        }
        finally
        {

        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            try
            {
                await JSRuntime.InvokeVoidAsync("shiftProposalWizard");
            }
            catch (Exception e)
            {

            }
        }
    }

    private void OnAccountSelected(string id)
        => Request.BrokerId = id;

    private void OnClientReferralSelected(int id)
        => Request.ClientReferralStatusId = id;

    private async Task OnSubmitAsync()
    {
        try
        {
            var response = await _clientRestService.UpdateCommercialClientAsync(Request);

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