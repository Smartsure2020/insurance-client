namespace Insurance.Client.Pages.Forms;

public sealed partial class FormAdminGrid
{
    PageControl Page = PageControl.Grid;
    int _selectedFormId;

    void OnReset()
    {

    }

    void OnSearch()
    {

    }

    void OnFormSelected(int id)
    {
        _selectedFormId = id;
        Page = PageControl.Form;
    }

    enum PageControl
    {
        Grid,
        Form
    }
}
