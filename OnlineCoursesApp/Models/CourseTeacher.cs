using System;
using System.Collections.Generic;

namespace OnlineCoursesApp.Models;

public partial class CourseTeacher
{
    public int IdCourseTeacher { get; set; }

    public int IdTeacher { get; set; }

    public int IdCourse { get; set; }

    public virtual Course IdCourseNavigation { get; set; } = null!;

    public virtual Teacher IdTeacherNavigation { get; set; } = null!;
}
