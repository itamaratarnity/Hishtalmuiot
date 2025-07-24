using TaskBaseApp.Models;

namespace TaskBaseApp.ViewModels
{
    [QueryProperty(nameof(id), "id")]
    [QueryProperty(nameof(comments), "description")]
    [QueryProperty(nameof(CurrentTask), "selectedTask")]
    public class TaskDetailsPageViewModel : ViewModelBase
    {
        private UserTask? _selectedTask;
        private string id;
        private string comments;

        public UserTask CurrentTask
        {
            get => _selectedTask;
            set
            {
                if (_selectedTask != value)
                {
                    _selectedTask = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ID
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Comments
        {
            get => comments;
            set
            {
                if (comments != value)
                {
                    comments = value;
                    OnPropertyChanged();
                }
            }
        }

        public TaskDetailsPageViewModel()
        {
            // Initialize properties or commands here if needed
        }

    }

}
