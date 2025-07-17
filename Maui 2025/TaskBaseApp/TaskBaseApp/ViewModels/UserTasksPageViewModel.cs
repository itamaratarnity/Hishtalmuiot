

using System.Windows.Input;
using TaskBaseApp.Models;
using TaskBaseApp.Service;

namespace TaskBaseApp.ViewModels;

public class UserTasksPageViewModel : ViewModelBase
{

    #region Services
    ITaskServices taskServices;
    #endregion

    #region Fields
    string _searchText = string.Empty;
    List<UserTask> _allTasks = new List<UserTask>();
    #endregion

    #region Properties
    public string SearchText
    {
        get => _searchText; 
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged(); // Notify the UI about the change
                (ClearFilterCommand as Command)?.ChangeCanExecute(); // Update the CanExecute state of the ClearFilterCommand
            }
        }
    }
    #endregion

    #region Commands
    public ICommand SearchCommand
    {
        get;
    }

    public ICommand ClearFilterCommand
    {
        get;
    }
    #endregion

    public UserTasksPageViewModel(ITaskServices taskServices)
    {
        this.taskServices = taskServices;
        this.SearchCommand = new Command(OnSearch);
        ClearFilterCommand = new Command(OnClearFilter, () => string.IsNullOrEmpty(SearchText));
        _allTasks = taskServices.GetTasks(1).Result; // Assuming userId is 1 for demonstration
    }

    private void OnClearFilter()
    {
        SearchText = string.Empty; // Clear the search text
        OnPropertyChanged(nameof(SearchText)); // Notify the UI about the change
    }

    private void OnSearch()
    {
        //this.taskServices.
    }
   
}

