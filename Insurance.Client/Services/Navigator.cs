using Microsoft.AspNetCore.Components;

namespace Insurance.Client.Services;

public sealed class Navigator : INavigator
{
    private readonly NavigationManager _navManager;

    public Navigator(NavigationManager navManager)
    {
        _navManager = navManager;
    }

    public void GoToForm(int id) => _navManager.NavigateTo($"/form/{id}");

    public void GoToClientPortal(string key) => _navManager.NavigateTo($"/clientdatacapture/{key}");
}
