using Insurance.Client.Contracts.Reponses;

namespace Insurance.Client.UiUnits.Forms.Common;

public sealed partial class StratysDebitOrder
{

    [Parameter] public ClientDetailResponse Client { get; set; } = new();
}
