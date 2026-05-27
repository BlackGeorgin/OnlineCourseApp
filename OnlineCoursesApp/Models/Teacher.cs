using System;
using System.Collections.Generic;

namespace OnlineCoursesApp.Models;

public partial class Teacher
{
    public int IdTeacher { get; set; }

    public int IdUser { get; set; }

    public virtual ICollection<CourseTeacher> CourseTeachers { get; set; } = new List<CourseTeacher>();

    public virtual User IdUserNavigation { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
