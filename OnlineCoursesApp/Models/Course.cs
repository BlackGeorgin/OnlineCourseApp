using System;
using System.Collections.Generic;

namespace OnlineCoursesApp.Models;

public partial class Course
{
    public int IdCourse { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Category { get; set; } = null!;

    public decimal Cost { get; set; }

    public virtual ICollection<CourseTeacher> CourseTeachers { get; set; } = new List<CourseTeacher>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
