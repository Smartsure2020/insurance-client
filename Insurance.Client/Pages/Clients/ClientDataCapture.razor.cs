using Blazored.LocalStorage;
using Insurance.Client.Models.Temp;

namespace Insurance.Client.Pages.Clients;

public sealed partial class ClientDataCapture
{
    [Inject] private ILocalStorageService _localStorageService { get; set; }

    [Parameter] public string Key { get; set; }

    PageControl Page { get; set; } = PageControl.List;
    int _selectedFormId;

    SelectionDbType SelectionDbType { get; set; } = new();
    List<FormTempDto> SelectedForms { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        var firtKey = $"{Key}_firstKey";
        var secondKey = $"{Key}_secondKey";

        var dict = await _localStorageService.GetItemAsync<List<FormTempDto>>(firtKey);
        var dict2 = await _localStorageService.GetItemAsync<SelectionDbType>(secondKey);

        SelectionDbType = dict2;
        SelectedForms = dict;
    }

    async Task OnSubmit()
    {
        var firtKey = $"{Key}_firstKey";
        var form = SelectedForms.Where(c => c.Id == _selectedFormId).FirstOrDefault();
        form.Complete = true;
        await _localStorageService.SetItemAsync(firtKey, SelectedForms);

        var tempList = await _localStorageService.GetItemAsync<List<TempDate>>("database") ?? new List<TempDate>();
        var clientData = tempList.Where(c => c.Client.Id == SelectionDbType.Client.Id).FirstOrDefault();
        clientData.Opened = true;
        var formListItem = clientData.Forms.Where(c => c.Id != _selectedFormId).FirstOrDefault();
        formListItem.Complete = true;
        await _localStorageService.SetItemAsync("database", tempList);
        Page = PageControl.List;
    }

    enum PageControl
    {
        List,
        Form
    }
}
