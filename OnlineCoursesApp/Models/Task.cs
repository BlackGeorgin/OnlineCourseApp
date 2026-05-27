using System;
using System.Collections.Generic;

namespace OnlineCoursesApp.Models;

public partial class Task
{
    public int IdTask { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int IdCourse { get; set; }

    public int IdTeacher { get; set; }

    public virtual Course IdCourseNavigation { get; set; } = null!;

    public virtual Teacher IdTeacherNavigation { get; set; } = null!;

    public virtual ICollection<StudentTask> StudentTasks { get; set; } = new List<StudentTask>();
}
