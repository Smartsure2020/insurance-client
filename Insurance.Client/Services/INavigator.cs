namespace Insurance.Client.Services;

public interface INavigator
{
    void GoToForm(int id);
    void GoToClientPortal(string key);
}
