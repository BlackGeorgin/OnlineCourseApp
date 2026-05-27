using System;
using System.Collections.Generic;

namespace OnlineCoursesApp.Models;

public partial class Student
{
    public int IdStudent { get; set; }

    public int IdUser { get; set; }

    public virtual User IdUserNavigation { get; set; } = null!;

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual ICollection<StudentTask> StudentTasks { get; set; } = new List<StudentTask>();
}
