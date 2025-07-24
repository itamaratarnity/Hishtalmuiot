using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskBaseApp.Models;

namespace TaskBaseApp.ViewModels
{
	//[QueryProperty(nameof(TaskId), nameof(TaskId))]
    public class TaskDetailsPageViewModel:ViewModelBase
	{
		private UserTask? _selectedTask;



		public TaskDetailsPageViewModel()
		{
			// Initialize properties or commands here if needed
		}
		// Add properties, commands, and methods for the TaskDetailsPage functionality
	}
	
}
