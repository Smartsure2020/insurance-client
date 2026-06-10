using Insurance.Client.Contracts.Reponses;

namespace Insurance.Client.UiUnits.Forms.Common;

public sealed partial class NewBusinessChecklist
{
    [Parameter] public ClientDetailResponse Client { get; set; } = new();
}
