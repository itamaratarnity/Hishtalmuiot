using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using TaskBaseApp.Models;
using TaskBaseApp.Models.DTOS;

namespace TaskBaseApp.Models
{
	/// <summary>
	/// מייצג תגובה למשימה.
	/// </summary>
	public class TaskComment
	{
		/// <summary>
		/// מזהה ייחודי של התגובה.
		/// </summary>
		public int CommentId
		{
			get; set;
		}

		/// <summary>
		/// המשימה המשויכת לתגובה.
		/// </summary>
		public UserTask? Task
		{
			get; set;
		}

		/// <summary>
		/// תוכן התגובה.
		/// </summary>
		public string Comment { get; set; } = null!;

		/// <summary>
		/// תאריך יצירת התגובה.
		/// </summary>
		public DateOnly CommentDate
		{
			get; set;
		}

		/// <summary>
		/// בנאי ריק.
		/// </summary>
		public TaskComment()
		{
		}

        public TaskComment(TaskCommentDTO taskCommentDTO)
        {
            CommentId = taskCommentDTO.CommentId;
            Task = taskCommentDTO.Task != null ? new UserTask(taskCommentDTO.Task) : null;
            Comment = taskCommentDTO.Comment;
            CommentDate = new DateOnly(taskCommentDTO.CommentDate.Year, taskCommentDTO.CommentDate.Month, taskCommentDTO.CommentDate.Day);
        }
    }
}