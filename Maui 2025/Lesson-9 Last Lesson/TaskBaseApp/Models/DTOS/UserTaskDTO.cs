using SQLite;
using SQLiteNetExtensions.Attributes;


namespace TaskBaseApp.Models.DTOS;

/// <summary>
/// מייצג משימה של משתמש.
/// </summary>
/// 
[Table("UserTasks")]
public class UserTaskDTO
{
    /// <summary>
    /// מזהה ייחודי של המשימה.
    /// </summary>
    /// 
    [PrimaryKey, AutoIncrement]
    public int TaskId
    {
        get; set;
    }

    [ForeignKey(typeof(User))]
    public int UserId { get; set; }

    /// <summary>
    /// המשתמש המשויך למשימה.
    /// </summary>
    /// 
    [OneToOne(CascadeOperations = CascadeOperation.CascadeRead)]
    public User? User
    {
        get; set;
    }


    [ForeignKey(typeof(UrgencyLevel))]
    public int UrgencyLevelId { get; set; }
    [OneToOne(CascadeOperations = CascadeOperation.CascadeRead)]
    public UrgencyLevel? UrgencyLevel
    {
        get; set;
    }

    /// <summary>
    /// תיאור המשימה.
    /// </summary>
    public string TaskDescription { get; set; } = null!;

    /// <summary>
    /// תאריך היעד לביצוע המשימה.
    /// </summary>
    public DateTime TaskDueDate
    {
        get; set;
    }

    /// <summary>
    /// תאריך הביצוע בפועל של המשימה. יכול להיות ריק אם המשימה טרם הושלמה.
    /// </summary>
    public DateTime? TaskActualDate
    {
        get; set;
    }

    /// <summary>
    /// רשימת התגובות למשימה.
    /// </summary>
    /// 
    [OneToMany(CascadeOperations = CascadeOperation.CascadeRead | CascadeOperation.CascadeDelete)]
    public List<TaskCommentDTO> TaskComments { get; set; } = new List<TaskCommentDTO>();

    /// <summary>
    /// כתובת URL של תמונה המשויכת למשימה.
    /// </summary>
    public string TaskImage { get; set; } = null!;

    /// <summary>
    /// בנאי ריק.
    /// </summary>
    public UserTaskDTO()
    {
    }

    public UserTaskDTO(UserTask t)
    {
        TaskId = t.TaskId;
        UserId = t.User?.UserId ?? 0;
        UrgencyLevelId = t.UrgencyLevel?.UrgencyLevelId ?? 0;
        User = t.User;
        UrgencyLevel = t.UrgencyLevel;
        TaskDescription = t.TaskDescription;
        TaskDueDate = t.TaskDueDate.ToDateTime(TimeOnly.MinValue);
        TaskImage = t.TaskImage;
        TaskActualDate = (DateTime) t.TaskActualDate?.ToDateTime(TimeOnly.MinValue);
        UrgencyLevel = t.UrgencyLevel;
        TaskComments = t.TaskComments.Select(c => new TaskCommentDTO(c)).ToList();
    }
    

}