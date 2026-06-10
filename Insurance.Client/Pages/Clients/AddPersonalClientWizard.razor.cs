using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Enums;
using Insurance.Client.Http;
using Microsoft.JSInterop;
using Ojave.Core.Extensions;

namespace Insurance.Client.Pages.Clients;

public sealed partial class AddPersonalClientWizard
{
    [Inject] private IJSRuntime JSRuntime { get; set; }
    [Inject] private IInternalRestService _internalRestService { get; set; }
    [Inject] private IBrokerRestService _brokerRestService { get; set; }
    [Inject] private IClientRestService _clientRestService { get; set; }

    [Parameter] public EventCallback OnSubmitComplete { get; set; }
    [Parameter] public EventCallback<bool> OnCancel { get; set; }

    private List<AccountItemResponse> Brokers { get; set; } = [];
    private List<DropdownResponse> ReferralStatuses { get; set; } = [];
    private List<DropdownResponse> PersonalInsuranceTypes { get; set; } = [];
    private List<DropdownResponse> Companies { get; set; } = new();
    private List<DropdownResponse> InsurancePeriods { get; set; } = [];

    private CreateAccountRequest Request { get; set; } = new();

    string dropdownWidth = "250px";
    string fontSize = "15px";

    protected override async Task OnInitializedAsync()
    {
        try
        {
            var brokerTask = _brokerRestService.GetBrokersAsync();
            var referralStatusTask = _internalRestService.GetDropdownAsync(DropdownEnum.ReferralStatuses);
            var periodTask = _internalRestService.GetDropdownAsync(DropdownEnum.InsurancePeriods);
            var insuranceTypeTask = _internalRestService.GetDropdownAsync(DropdownEnum.PersonalInsuranceTypes);
            var companyResult = _internalRestService.GetDropdownAsync(DropdownEnum.Company);

            await Task.WhenAll(referralStatusTask, periodTask, insuranceTypeTask, companyResult, brokerTask);

            ReferralStatuses = referralStatusTask.Result;
            PersonalInsuranceTypes = insuranceTypeTask.Result;
            InsurancePeriods = periodTask.Result;
            Companies = companyResult.Result;
            Brokers = brokerTask.Result;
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
            await JSRuntime.InvokeVoidAsync("shiftProposalWizard");
        }
    }

    private void OnAccountSelected(string id)
        => Request.BrokerId = id;

    private void OnClientReferralSelected(int id)
        => Request.ClientReferralStatusId = id;

    private void OnCurrentInsuranceTypeSelected(int id)
        => Request.CurrentInsurance.InsuranceTypeId = id;

    private void OnQuotedInsuranceTypeSelected(int id)
        => Request.QuotedInsurance.InsuranceTypeId = id;

    private void OnCurrentInsurancePeriodSelected(int id)
        => Request.CurrentInsurance.InsurancePeriodId = id;

    private void OnQuotedInsurancePeriodSelected(int id)
        => Request.QuotedInsurance.InsurancePeriodId = id;

    private void OnIDNumberSet(ChangeEventArgs args)
    {
        try
        {
            Request.IdNumber = args?.Value?.ToString();
        }
        catch (Exception)
        {
            Request.IdNumber = string.Empty;
        }
    }

    private void OnIDNumberComplete()
        => Request.DateOfBirth = Request.IdNumber.ExtractDateOfBirth();

    private async Task OnSubmitAsync()
    {
        try
        {
            var response = await _clientRestService.CreatePersonalClientAsync(Request);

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