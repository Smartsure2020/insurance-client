using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Http;
using Insurance.Client.Services;

namespace Insurance.Client.Pages.Forms;

public sealed partial class SignForm
{
    [Inject] private IClientRestService _clientRestService { get; set; }
    [Inject] private IInternalRestService _internalRestService { get; set; }
    [Inject] private IInsuranceRestService _insuranceRestService { get; set; }
    [Inject] private IDocumentRestService _documentRestService { get; set; }
    [Inject] private IComponentService _componentService { get; set; }

    [Parameter] public int Id { get; set; } = 4;
    [Parameter] public string AccountId { get; set; }
    [Parameter] public ClientDetailResponse ClientDetail { get; set; } = new();

    private bool _signModalState, _setSigned;

    private AccountItemResponse Profile { get; set; } = new();
    private List<PersonalInsuranceResponse?> InsurancePolicies { get; set; } = [];
    private PersonalInsuranceResponse? CurrentInsurance { get; set; } = new();
    private PersonalInsuranceResponse? QuotedInsurance { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingHandler.StartLoading();

            Profile = await _clientRestService.GetPersonalClientsAsync(AccountId);
            await FetchInsurancePoliciesAsync();
        }
        catch (Exception e)
        {

        }
        finally
        {

        }
    }

    private async Task FetchInsurancePoliciesAsync()
    {
        InsurancePolicies = await _insuranceRestService.PersonalPoliciesAsync(new PersonalInsuranceRequest
        {
            AccountId = AccountId
        });

        HandleCurrentInsurance();
    }

    private void HandleCurrentInsurance()
    {
        var policies = InsurancePolicies.Take(2).ToList();
        CurrentInsurance = policies.Where(c => c.IsQuote == false).FirstOrDefault() ?? new();
        QuotedInsurance = policies.Where(c => c.IsQuote).FirstOrDefault() ?? new();
    }

    private void OnSignatureAdded(string signature)
    {
        Profile.Signature = signature;
        _componentService.SwitchState(ref _signModalState);
    }

    private async Task RemoveSignature()
    {
        try
        {
            var response = await _documentRestService.RemoveSignatureAsync(AccountId);

            if (!response.IsSuccessStatusCode)
            {
                return;
            }

            Profile.Signature = string.Empty;
        }
        catch (Exception e)
        {

        }
    }
}