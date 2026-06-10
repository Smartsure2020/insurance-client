using Insurance.Client.Contracts.Reponses;

namespace Insurance.Client.UiUnits.Forms.Common;

public sealed partial class FeeConsent
{
    [Parameter] public ClientDetailResponse Client { get; set; } = new();
}
