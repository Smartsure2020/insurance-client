using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Enums;
using Insurance.Client.Http;
using Microsoft.JSInterop;
using Ojave.Core.Extensions;

namespace Insurance.Client.Pages.Clients;

public sealed partial class UpdatePersonalClientWizard
{
    [Inject] private IJSRuntime JSRuntime { get; set; }
    [Inject] private IInternalRestService _internalRestService { get; set; }
    [Inject] private IBrokerRestService _brokerRestService { get; set; }
    [Inject] private IClientRestService _clientRestService { get; set; }

    [Parameter] public AccountItemResponse AccountDetails { get; set; } = new();
    [Parameter] public EventCallback OnSubmitComplete { get; set; }
    [Parameter] public EventCallback<bool> OnCancel { get; set; }

    private List<AccountItemResponse> Brokers { get; set; } = [];
    private List<DropdownResponse> ReferralStatuses { get; set; } = [];
    private List<DropdownResponse> PersonalInsuranceTypes { get; set; } = [];
    private List<DropdownResponse> Companies { get; set; } = [];
    private List<DropdownResponse> InsurancePeriods { get; set; } = [];

    private UpdatePersonalAccountRequest Request { get; set; } = new();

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

            Request.AccountId = AccountDetails.Id;
            Request.BrokerId = AccountDetails.BrokerId;
            Request.DateOfBirth = AccountDetails.DateOfBirth;
            Request.ClientReferralStatusId = AccountDetails.ClientReferralStatusId;
            Request.ClientStatusId = AccountDetails.ClientStatusId;
            Request.Bank = AccountDetails.Bank;
            Request.BankAccountType = AccountDetails.BankAccountType;
            Request.BankAccountNumber = AccountDetails.BankAccountNumber;
            Request.BranchCode = AccountDetails.BranchCode;
            Request.BranchName = AccountDetails.BranchName;
            Request.Cell = AccountDetails.Cell;
            Request.Email = AccountDetails.Email;
            Request.Initials = AccountDetails.Initials;
            Request.Referrer = AccountDetails.Referrer;
            Request.AddressOne = AccountDetails.AddressOne;
            Request.AddressThree = AccountDetails.AddressThree;
            Request.AddressTwo = AccountDetails.AddressTwo;
            Request.CompanyId = AccountDetails.CompanyId;
            Request.IdNumber = AccountDetails.IdNumber;
            Request.CDPPoints = AccountDetails.CDPPoints;
            Request.UnderSupervision = AccountDetails.UnderSupervision;
            Request.FirstName = AccountDetails.FirstName;
            Request.LastName = AccountDetails.LastName;
            Request.Insurer = AccountDetails.Insurer;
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
            var response = await _clientRestService.UpdatePersonalClientAsync(Request);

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