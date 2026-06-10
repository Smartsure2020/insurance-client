using Insurance.Client.Contracts.Reponses;

namespace Insurance.Client.UiUnits.Forms.Common;

public sealed partial class BrokerAuthorisation
{
    [Parameter] public ClientDetailResponse Client { get; set; } = new();
    [Parameter] public bool SetSigned { get; set; }
    [Parameter] public string Signature { get; set; } = string.Empty;

}
