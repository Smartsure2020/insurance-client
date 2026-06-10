using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Enums;
using Insurance.Client.Http;
using Insurance.Client.Services;

namespace Insurance.Client.Pages.Clients;

public sealed partial class CommercialClientProfilePage
{
    [Inject] private IClaimRestService _claimRestService { get; set; }
    [Inject] private IClientRestService _clientRestService { get; set; }
    [Inject] private IInternalRestService _internalRestService { get; set; }
    [Inject] private IInsuranceRestService _insuranceRestService { get; set; }
    [Inject] private IComponentService _componentService { get; set; }
    [Inject] private NavigationManager _navigationManager { get; set; }

    [Parameter] public int CompanyId { get; set; }

    private CompanyItemResponse CompanyProfile { get; set; } = new();
    private List<CommonInsuranceResponse?> InsurancePolicies { get; set; } = [];
    private List<CommonInsuranceResponse> HistoricInsurancePolicies { get; set; } = [];
    private List<CommercialClaimItemResponse> Claims { get; set; } = [];
    private List<DropdownResponse> ClaimStatuses { get; set; } = [];
    private List<DropdownResponse> CommercialClaimTypes { get; set; } = [];
    private CommonInsuranceResponse? CurrentInsurance { get; set; } = new();
    private CommonInsuranceResponse? QuotedInsurance { get; set; } = new();

    private bool _addModalState, _addClaimModalState, _editModalState;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();
            CompanyProfile = await _clientRestService.GetOneCommercialAsync(CompanyId);
            await FetchInsurancePoliciesAsync();
            await FetchHistoricInsurancePoliciesAsync();
            await FetchClaimsAsync();

            ClaimStatuses = await _internalRestService.GetDropdownAsync(DropdownEnum.ClaimStatus);
            CommercialClaimTypes = await _internalRestService.GetDropdownAsync(DropdownEnum.CommercialClaimType);
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task OnCommercialCreateCompleted()
    {
        try
        {
            LoadingHandler.StartLoading();

            CompanyProfile = await _clientRestService.GetOneCommercialAsync(CompanyId);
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

            CompanyProfile = await _clientRestService.GetOneCommercialAsync(CompanyId);
            await FetchInsurancePoliciesAsync();
            await FetchHistoricInsurancePoliciesAsync();

            _componentService.SwitchState(ref _addModalState);
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

    private async Task FetchInsurancePoliciesAsync()
    {
        InsurancePolicies = await _insuranceRestService.CommercialPoliciesAsync(CompanyId);
        HandleCurrentInsurance();
    }

    private void HandleCurrentInsurance()
    {
        var policies = InsurancePolicies.Take(2).ToList();
        CurrentInsurance = policies.Where(c => c.IsQuote == false).FirstOrDefault() ?? new();
        QuotedInsurance = policies.Where(c => c.IsQuote).FirstOrDefault() ?? new();
    }

    private async Task FetchHistoricInsurancePoliciesAsync()
    {
        HistoricInsurancePolicies = await _insuranceRestService.HistoricCommercialPoliciesAsync(CompanyId);
    }

    private async Task FetchClaimsAsync()
    {
        Claims = await _claimRestService.CommercialClaimsAsync(CompanyId);
    }
}