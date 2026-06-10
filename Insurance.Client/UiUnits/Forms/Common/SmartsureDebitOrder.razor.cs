using Insurance.Client.Contracts.Reponses;

namespace Insurance.Client.UiUnits.Forms.Common;

public sealed partial class SmartsureDebitOrder
{
    [Parameter] public ClientDetailResponse Client { get; set; } = new();
}
