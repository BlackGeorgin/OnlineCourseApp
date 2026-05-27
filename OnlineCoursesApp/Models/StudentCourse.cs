using System;
using System.Collections.Generic;

namespace OnlineCoursesApp.Models;

public partial class StudentCourse
{
    public int IdStudentCourse { get; set; }

    public DateOnly StartDate { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly? ComplitionDate { get; set; }

    public int? IdCourse { get; set; }

    public int? IdStudent { get; set; }

    public virtual Course? IdCourseNavigation { get; set; }

    public virtual Student? IdStudentNavigation { get; set; }
}
