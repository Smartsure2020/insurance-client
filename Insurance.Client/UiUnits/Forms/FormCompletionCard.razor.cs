using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Models.Temp;

namespace Insurance.Client.UiUnits.Forms;

public sealed partial class FormCompletionCard
{
    [Parameter] public ClientDetailResponse Client { get; set; } = new();
    [Parameter] public List<FormTempDto> Forms { get; set; } = new();
    [Parameter] public DateTime Generated { get; set; }
    [Parameter] public bool Opened { get; set; }
    public List<FormTempDto> DisplayForms { get; set; } = new();

    protected override void OnInitialized()
    {
        DisplayForms = Forms.OrderByDescending(c => c.Complete).ToList();
        base.OnInitialized();
    }
}
