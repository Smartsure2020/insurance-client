using Blazored.LocalStorage;
using Insurance.Client.Models.Temp;

namespace Insurance.Client.Pages.Forms;

public sealed partial class FormCompletion
{
    [Inject] private ILocalStorageService _localStorageService { get; set; }
    public List<TempDate> ListData { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        ListData = await _localStorageService.GetItemAsync<List<TempDate>>("database") ?? new List<TempDate>();
    }
}
