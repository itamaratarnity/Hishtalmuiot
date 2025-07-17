

using System.Collections.ObjectModel;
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
    bool _hasError = false; 
    List<UserTask> _allTasks = new List<UserTask>();
    Task loadDataTask;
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
    public bool HasError
    {
        get => _hasError;
        set
        {
            if (_hasError != value)
            {
                _hasError = value;
                OnPropertyChanged();
            }
        }
    }   

    public ObservableCollection<UserTask> AllTasks
    {
        get;
        set;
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

    public ICommand LoadDataCommand
    {
        get;
    }

    public ICommand DeleteTaskCommand
    {
        get;
    }
    #endregion

    public UserTasksPageViewModel(ITaskServices taskServices)
    {
        this.taskServices = taskServices;
        this.SearchCommand = new Command(OnSearch);
        ClearFilterCommand = new Command(OnClearFilter, () => string.IsNullOrEmpty(SearchText));
        DeleteTaskCommand = new Command<UserTask>(DeleteTask);
        LoadDataCommand = new Command(async () => await GetTasksAsync(1));

        loadDataTask = GetTasksAsync(1); // Assuming user ID is 1 for demonstration purposes
        AllTasks = new ObservableCollection<UserTask>();

    }

    private void DeleteTask(UserTask obj)
    {
        AllTasks.Remove(obj);
    }

    private async Task? GetTasksAsync(int userid)
    {
        IsBusy = true;
        try
        {
            _allTasks = await taskServices.GetTasks(userid);
            AllTasks.Clear();
            foreach (var item in _allTasks)
            {
                AllTasks.Add(item);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error Loading tasks");
            HasError = true; // Set HasError to true if an exception occurs
        }
        finally
        {

        }
        IsBusy = false;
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

