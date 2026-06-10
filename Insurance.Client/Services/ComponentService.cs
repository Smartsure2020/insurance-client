using Microsoft.JSInterop;

namespace Insurance.Client.Services;

public sealed class ComponentService : IComponentService
{
    private readonly IJSRuntime _jsRuntime;

    public ComponentService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public void SwitchState(ref bool state)
        => state = !state;
}
