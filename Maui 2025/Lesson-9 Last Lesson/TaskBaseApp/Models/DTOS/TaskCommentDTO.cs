
using SQLite;
using SQLiteNetExtensions.Attributes;

namespace TaskBaseApp.Models.DTOS	
{
	/// <summary>
	/// מייצג תגובה למשימה.
	/// </summary>
	/// 
	[Table("TaskComments")]
    public class TaskCommentDTO
	{
		/// <summary>
		/// מזהה ייחודי של התגובה.
		/// </summary>
		/// 
		[PrimaryKey, AutoIncrement]
		public int CommentId
		{
			get; set;
		}

		[ForeignKey(typeof(UserTaskDTO))]
        public int TaskId { get; set; }
		/// <summary>
		/// המשימה המשויכת לתגובה.
		/// </summary>
		/// 
		[ManyToMany(typeof(UserTaskDTO), CascadeOperations = CascadeOperation.CascadeRead)]
        public UserTaskDTO? Task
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
		public DateTime CommentDate
		{
			get; set;
		}

		/// <summary>
		/// בנאי ריק.
		/// </summary>
		public TaskCommentDTO()
		{
		}

        public TaskCommentDTO(TaskComment taskComment)
        {
            CommentId = taskComment.CommentId;
            TaskId = taskComment!.Task!.TaskId;
            //Task = taskComment.Task != null ? new UserTaskDTO(taskComment.Task) : null;
            Comment = taskComment.Comment;
            CommentDate = (DateTime) taskComment.CommentDate.ToDateTime(TimeOnly.MinValue) ;

        }

    }
}