using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Http;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Insurance.Client.Components.Search;

public sealed partial class PredictiveAccountSearch
{
    [Inject] private IClientRestService _clientRestService { get; set; }
    [Inject] private IJSRuntime _jsRuntime { get; set; }

    [Parameter] public ClientListRequest SearchRequest { get; set; } = new();
    [Parameter] public EventCallback<(string id, string text)> OnSelected { get; set; }

    private List<AccountItemResponse> Options { get; set; } = [];

    private int selectedIndex = -1;
    private ElementReference optionContainerRef;

    private async Task OnFill(ChangeEventArgs args)
    {
        try
        {
            if (args.Value is null) return;

            var arg = args.Value?.ToString()?.ToLower();
            SearchRequest.SearchText = arg;

            Options = arg?.Length switch
            {
                >= 2 => await _clientRestService.GetPersonalClientsAsync(SearchRequest),
                0 => [],
                _ => Options
            };
        }
        catch (Exception)
        {
            Options = [];
        }
    }

    private async Task OnKeyDown(KeyboardEventArgs e)
    {
        try
        {
            if (e.Key == "ArrowDown" && selectedIndex < Options.Count - 1)
            {
                selectedIndex++;
                await ScrollToSelectedOption();
            }
            else if (e.Key == "ArrowUp" && selectedIndex > 0)
            {
                selectedIndex--;
                await ScrollToSelectedOption();
            }
            else if (e.Key == "Enter" && selectedIndex != -1)
            {
                var selectedItem = Options[selectedIndex];
                await OnSelection(selectedItem.Id, selectedItem.FirstName + " " + selectedItem.LastName);
                selectedIndex = -1;
                SearchRequest.SearchText = string.Empty;
                Options = [];
            }

            if (string.IsNullOrWhiteSpace(SearchRequest.SearchText))
            {
                selectedIndex = -1;
            }
        }
        catch (Exception)
        {

        }
    }

    private async Task ScrollToSelectedOption()
    {
        await _jsRuntime.InvokeVoidAsync("scrollToOption", optionContainerRef, selectedIndex);
    }

    private async Task OnSelection(string id, string description)
    {
        await OnSelected.InvokeAsync((id, description));
        SearchRequest.SearchText = null;
        Options = [];
    }
}