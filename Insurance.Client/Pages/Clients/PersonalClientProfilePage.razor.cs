using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Enums;
using Insurance.Client.Http;
using Insurance.Client.Services;

namespace Insurance.Client.Pages.Clients;

public sealed partial class PersonalClientProfilePage
{
    [Inject] private IClaimRestService _claimRestService { get; set; }
    [Inject] private IClientRestService _clientRestService { get; set; }
    [Inject] private IInternalRestService _internalRestService { get; set; }
    [Inject] private IInsuranceRestService _insuranceRestService { get; set; }
    [Inject] private IPolicyRestService _policyRestService { get; set; }
    [Inject] private IComponentService _componentService { get; set; }
    [Inject] private NavigationManager _navigationManager { get; set; }

    [Parameter] public string Id { get; set; }

    private AccountItemResponse Profile { get; set; } = new();
    private List<PersonalPolicyResponse> Policies { get; set; } = [];
    private List<PersonalInsuranceResponse?> InsurancePolicies { get; set; } = [];

    private PersonalInsuranceResponse? CurrentInsurance { get; set; } = new();
    private PersonalInsuranceResponse? QuotedInsurance { get; set; } = new();

    private List<PersonalInsuranceResponse> HistoricInsurancePolicies { get; set; } = [];
    private List<PersonalClaimItemResponse> Claims { get; set; } = [];
    private List<DropdownResponse> ClaimStatuses { get; set; } = [];
    private List<DropdownResponse> PersonalClaimTypes { get; set; } = [];
    private CreatePersonalPolicyRequest CreatePersonalPolicyRequest { get; set; } = new();
    private CreatePersonalClaimRequest CreatePersonalClaimRequest { get; set; } = new();
    private bool _addModalState, _addClaimModalState, _editModalState;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();

            Profile = await _clientRestService.GetPersonalClientsAsync(Id);
            await FetchInsurancePoliciesAsync();
            await FetchHistoricInsurancePoliciesAsync();
            await FetchClaimsAsync();

            ClaimStatuses = await _internalRestService.GetDropdownAsync(DropdownEnum.ClaimStatus);
            PersonalClaimTypes = await _internalRestService.GetDropdownAsync(DropdownEnum.PersonalClaimType);
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnPersonalCreateCompleted()
    {
        try
        {
            LoadingHandler.StartLoading();

            Profile = await _clientRestService.GetPersonalClientsAsync(Id);
            await FetchInsurancePoliciesAsync();
            await FetchHistoricInsurancePoliciesAsync();

            _componentService.SwitchState(ref _editModalState);
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnPolicyCreateCompleted()
    {
        try
        {
            LoadingHandler.StartLoading();

            Profile = await _clientRestService.GetPersonalClientsAsync(Id);
            await FetchInsurancePoliciesAsync();
            await FetchHistoricInsurancePoliciesAsync();

            _componentService.SwitchState(ref _editModalState);
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task FetchHistoricInsurancePoliciesAsync()
    {
        HistoricInsurancePolicies = await _insuranceRestService.HistoricPoliciesAsync(Id);
    }

    private async Task FetchInsurancePoliciesAsync()
    {
        InsurancePolicies = await _insuranceRestService.PersonalPoliciesAsync(new PersonalInsuranceRequest
        {
            AccountId = Id
        });

        HandleCurrentInsurance();
    }

    private void HandleCurrentInsurance()
    {
        var policies = InsurancePolicies.Take(2).ToList();
        CurrentInsurance = policies.Where(c => c.IsQuote == false).FirstOrDefault() ?? new();
        QuotedInsurance = policies.Where(c => c.IsQuote).FirstOrDefault() ?? new();
    }

    private async Task FetchClaimsAsync()
    {
        Claims = await _claimRestService.PersonalClaimsAsync(new PersonalClaimListRequest()
        {
            AccountId = Id
        });
    }

    private async Task OnCreatePolicy()
    {
        try
        {
            CreatePersonalPolicyRequest.AccountId = Id;
            var resposne = await _policyRestService.CreatePersonalPolicyAsync(CreatePersonalPolicyRequest);

            if (!resposne.IsSuccessStatusCode)
            {
                return;
            }

            await FetchInsurancePoliciesAsync();
            _componentService.SwitchState(ref _addModalState);
        }
        catch (Exception e)
        {

        }
    }

    private async Task OnCreateClaim()
    {
        try
        {
            CreatePersonalClaimRequest.AccountId = Id;
            var resposne = await _claimRestService.CreatePersonalClaim(CreatePersonalClaimRequest);

            if (!resposne.IsSuccessStatusCode)
            {
                return;
            }

            await FetchClaimsAsync();
            _componentService.SwitchState(ref _addClaimModalState);
        }
        catch (Exception e)
        {

        }
    }
}