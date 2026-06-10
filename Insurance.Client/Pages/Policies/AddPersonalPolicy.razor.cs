using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Enums;
using Insurance.Client.Http;

namespace Insurance.Client.Pages.Policies;

public sealed partial class AddPersonalPolicy
{
    [Inject] private IInternalRestService _internalRestService { get; set; }
    [Inject] private IInsuranceRestService _insuranceRestService { get; set; }

    [Parameter] public string AccountId { get; set; }
    [Parameter] public EventCallback OnSubmitComplete { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private List<DropdownResponse> PersonalInsuranceTypes { get; set; } = [];
    private List<DropdownResponse> InsurancePeriods { get; set; } = [];
    private CreatePersonalQuotedInsurance Request { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            var periodTask = _internalRestService.GetDropdownAsync(DropdownEnum.InsurancePeriods);
            var insuranceTypeTask = _internalRestService.GetDropdownAsync(DropdownEnum.PersonalInsuranceTypes);

            await Task.WhenAll(periodTask, insuranceTypeTask);

            PersonalInsuranceTypes = insuranceTypeTask.Result;
            InsurancePeriods = periodTask.Result;
        }
        catch (Exception e)
        {

        }
        finally
        {

        }
    }

    private void OnCurrentInsuranceTypeSelected(int id)
        => Request.InsuranceTypeId = id;
    private void OnCurrentInsurancePeriodSelected(int id)
        => Request.InsurancePeriodId = id;

    private async Task SubmitAsync()
    {
        try
        {
            Request.AccountId = AccountId;
            var response = await _insuranceRestService.CreatePersonalAsync(Request);

            if (!response.IsSuccessStatusCode)
            {
                return;
            }

            await OnSubmitComplete.InvokeAsync();
        }
        catch (Exception e)
        {

        }
        finally
        {

        }
    }
}