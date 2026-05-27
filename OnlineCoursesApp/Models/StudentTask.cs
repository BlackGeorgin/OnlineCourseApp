using System;
using System.Collections.Generic;

namespace OnlineCoursesApp.Models;

public partial class StudentTask
{
    public int IdStudentTask { get; set; }

    public int IdStudent { get; set; }

    public int IdTask { get; set; }


    public string? StudentSResponse { get; set; }

    public int? Rating { get; set; }

    public virtual Student IdStudentNavigation { get; set; } = null!;

    public virtual Task IdTaskNavigation { get; set; } = null!;
}
