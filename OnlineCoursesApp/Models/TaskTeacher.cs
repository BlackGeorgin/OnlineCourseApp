using System;
using System.Collections.Generic;

namespace OnlineCoursesApp.Models;

public partial class TaskTeacher
{
    public string Задание { get; set; } = null!;

    public string Описание { get; set; } = null!;

    public string? ОтветУченика { get; set; }

    public string? Преподаватель { get; set; }

    public int? Оценка { get; set; }
}
