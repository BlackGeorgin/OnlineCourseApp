using Microsoft.EntityFrameworkCore;
using OnlineCoursesApp.Models;
using ModelTask = OnlineCoursesApp.Models.Task;
using OnlineCoursesApp.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OnlineCoursesApp.Views
{
    public partial class TeacherView : Page
    {
        private readonly OnlineCoursesContext _dbContext;
        private ModelTask? _selectedTask;
        private StudentTask? _selectedStudentTask;
        private string _currentSection = "Tasks";
        private int _teacherId;

        public TeacherView()
        {
            InitializeComponent();
            LoadLogo();
            _dbContext = new OnlineCoursesContext();
            DataContext = AuthService.CurrentUser;
            LoadTeacherId();
            LoadTasks();
            if (ExportButton != null) ExportButton.Visibility = Visibility.Collapsed;
            HighlightActiveSection("Tasks");
        }

        private void HighlightActiveSection(string section)
        {
            var btnTasks = this.FindName("BtnShowTasks") as Button;
            var btnNewTask = this.FindName("BtnNewTask") as Button;
            var btnCourses = this.FindName("BtnShowCourses") as Button;
            var btnStudents = this.FindName("BtnShowStudents") as Button;
            var btnResponses = this.FindName("BtnShowResponses") as Button;

            var normal = (System.Windows.Media.Brush)FindResource("SecondaryBrush");
            var activeBrush = (System.Windows.Media.Brush)FindResource("AccentBrush");

            if (btnTasks != null) btnTasks.Background = normal;
            if (btnNewTask != null) btnNewTask.Background = normal;
            if (btnCourses != null) btnCourses.Background = normal;
            if (btnStudents != null) btnStudents.Background = normal;
            if (btnResponses != null) btnResponses.Background = normal;

            if (section == "Tasks" && btnTasks != null) btnTasks.Background = activeBrush;
            if (section == "NewTask" && btnNewTask != null) btnNewTask.Background = activeBrush;
            if (section == "Courses" && btnCourses != null) btnCourses.Background = activeBrush;
            if (section == "Students" && btnStudents != null) btnStudents.Background = activeBrush;
            if (section == "Responses" && btnResponses != null) btnResponses.Background = activeBrush;
        }

        private void ShowResponses_Click(object sender, RoutedEventArgs e)
        {
            if (ExportButton != null) ExportButton.Visibility = Visibility.Visible;
            _currentSection = "Responses";
            HighlightActiveSection("Responses");
            LoadResponses(null);
        }


        private void LoadLogo()
        {
            try
            {
                var baseDir = System.AppDomain.CurrentDomain.BaseDirectory;
                var jpg = System.IO.Path.Combine(baseDir, "Resources", "logo.jpg");
                var png = System.IO.Path.Combine(baseDir, "Resources", "logo.png");
                var ico = System.IO.Path.Combine(baseDir, "Resources", "app.ico");
                string path = null;
                if (System.IO.File.Exists(jpg)) path = jpg;
                else if (System.IO.File.Exists(png)) path = png;
                else if (System.IO.File.Exists(ico)) path = ico;
                if (path != null && LogoImage != null)
                {
                    LogoImage.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(path));
                }
            }
            catch { }
        }

        private void LoadTeacherId()
        {
            var currentUserId = AuthService.CurrentUser != null ? AuthService.CurrentUser.IdUser : 0;
            var teacher = _dbContext.Teachers.FirstOrDefault(t => t.IdUser == currentUserId);
            if (teacher != null)
            {
                _teacherId = teacher.IdTeacher;
            }
        }

        private void LoadTasks()
        {
            var tasks = _dbContext.Tasks
                .Include(t => t.IdCourseNavigation)
                .Where(t => t.IdTeacher == _teacherId)
                .Select(t => new
                {
                    IdTask = t.IdTask,
                    t.Title,
                    t.Description,
                    CourseTitle = t.IdCourseNavigation != null ? t.IdCourseNavigation.Title : ""
                })
                .ToList();

            ListView.ItemsSource = tasks;
            ListView.SelectedValuePath = "IdTask";
            ListView.DisplayMemberPath = "Title";
            TaskForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;
            if (ExportButton != null) ExportButton.Visibility = Visibility.Collapsed;
            HighlightActiveSection("Tasks");
        }

        private void LoadCourses()
        {
            var courses = _dbContext.CourseTeachers
                .Include(ct => ct.IdCourseNavigation)
                .Where(ct => ct.IdTeacher == _teacherId)
                .Select(ct => new
                {
                    IdCourse = ct.IdCourseNavigation.IdCourse,
                    ct.IdCourseNavigation.Title,
                    ct.IdCourseNavigation.Description,
                    ct.IdCourseNavigation.Category,
                    Cost = ct.IdCourseNavigation.Cost.ToString("C")
                })
                .ToList();

            ListView.ItemsSource = courses;
            ListView.SelectedValuePath = null;
            ListView.DisplayMemberPath = "Title";
            TaskForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;
            if (ExportButton != null) ExportButton.Visibility = Visibility.Collapsed;
            HighlightActiveSection("Courses");
        }

        private void ExportResponses_Click(object sender, RoutedEventArgs e)
        {
            ExportResponsesToCsv();
        }

        private void LoadResponses(int? courseId = null)
        {
            var responses = _dbContext.StudentTasks
                .Include(st => st.IdStudentNavigation).ThenInclude(s => s.IdUserNavigation)
                .Include(st => st.IdTaskNavigation).ThenInclude(t => t.IdCourseNavigation)
                .Where(st => st.IdTaskNavigation != null && st.IdTaskNavigation.IdTeacher == _teacherId)
                .Where(st => courseId == null || (st.IdTaskNavigation != null && st.IdTaskNavigation.IdCourse == courseId))
                .Select(st => new
                {
                    StudentName = st.IdStudentNavigation.IdUserNavigation.Name + " " + st.IdStudentNavigation.IdUserNavigation.Surname,
                    TaskTitle = st.IdTaskNavigation.Title,
                    TaskDescription = st.IdTaskNavigation.Description,
                    CourseTitle = st.IdTaskNavigation.IdCourseNavigation != null ? st.IdTaskNavigation.IdCourseNavigation.Title : "",
                    StudentResponse = st.StudentSResponse ?? "",
                    Rating = st.Rating != null ? st.Rating.ToString() : "Не оценено",
                    TaskId = st.IdTask,
                    StudentTaskId = st.IdStudentTask
                })
                .ToList();

            ListView.ItemsSource = responses;
            ListView.SelectedValuePath = "StudentTaskId";
            ListView.DisplayMemberPath = "StudentName";
            TaskForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;
            if (ExportButton != null) ExportButton.Visibility = Visibility.Visible;
        }

        private void ExportResponsesToCsv()
        {
            var responses = _dbContext.StudentTasks
                .Include(st => st.IdStudentNavigation).ThenInclude(s => s.IdUserNavigation)
                .Include(st => st.IdTaskNavigation).ThenInclude(t => t.IdCourseNavigation)
                .Where(st => st.IdTaskNavigation != null && st.IdTaskNavigation.IdTeacher == _teacherId)
                .Select(st => new
                {
                    Student = st.IdStudentNavigation.IdUserNavigation.Name + " " + st.IdStudentNavigation.IdUserNavigation.Surname,
                    Course = st.IdTaskNavigation.IdCourseNavigation != null ? st.IdTaskNavigation.IdCourseNavigation.Title : "",
                    Task = st.IdTaskNavigation.Title,
                    Description = st.IdTaskNavigation.Description,
                    Response = st.StudentSResponse ?? "",
                    Rating = st.Rating != null ? st.Rating.ToString() : ""
                })
                .ToList();

            if (responses.Count == 0)
            {
                MessageBox.Show("Нет ответов для экспорта", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new Microsoft.Win32.SaveFileDialog()
            {
                FileName = "Responses",
                DefaultExt = ".xls",
                Filter = "Excel files (*.xls)|*.xls"
            };

            bool? result = dlg.ShowDialog();
            if (result == true)
            {
                try
                {
                    using (var writer = new System.IO.StreamWriter(dlg.FileName, false, System.Text.Encoding.UTF8))
                    {
                        writer.WriteLine("<html><head><meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\"/></head><body>");
                        writer.WriteLine("<table border=\"1\">\n<tr><th>Student</th><th>Course</th><th>Task</th><th>Description</th><th>Response</th><th>Rating</th></tr>");
                        foreach (var r in responses)
                        {
                            writer.WriteLine($"<tr><td>{System.Net.WebUtility.HtmlEncode(r.Student)}</td><td>{System.Net.WebUtility.HtmlEncode(r.Course)}</td><td>{System.Net.WebUtility.HtmlEncode(r.Task)}</td><td>{System.Net.WebUtility.HtmlEncode(r.Description)}</td><td>{System.Net.WebUtility.HtmlEncode(r.Response)}</td><td>{System.Net.WebUtility.HtmlEncode(r.Rating)}</td></tr>");
                        }
                        writer.WriteLine("</table></body></html>");
                    }
                    MessageBox.Show("Экспорт завершен", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ShowTasks_Click(object sender, RoutedEventArgs e)
        {
            _currentSection = "Tasks";
            ListView.SelectedValuePath = "IdTask";
            LoadTasks();
        }

        private void ShowNewTask_Click(object sender, RoutedEventArgs e)
        {
            _selectedTask = null;
            TaskTitleBox.Text = string.Empty;
            TaskDescBox.Text = string.Empty;
            var firstCourse = _dbContext.CourseTeachers
                .Include(ct => ct.IdCourseNavigation)
                .Where(ct => ct.IdTeacher == _teacherId)
                .Select(ct => ct.IdCourseNavigation)
                .FirstOrDefault();
            if (firstCourse != null)
            {
                var tc = this.FindName("TaskCourseText") as TextBlock;
                if (tc != null) tc.Text = firstCourse.Title;
            }
            TaskForm.Visibility = Visibility.Visible;
            ListView.Visibility = Visibility.Collapsed;
            _currentSection = "NewTask";
            HighlightActiveSection("NewTask");
        }

        private void ShowCourses_Click(object sender, RoutedEventArgs e)
        {
            _currentSection = "Courses";
            ListView.SelectedValuePath = null;
            LoadCourses();
        }

        //private void ShowStudents_Click(object sender, RoutedEventArgs e)
        //{
        //}

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListView.SelectedItem != null)
            {
                int? selectedTaskId = null;
                if (ListView.SelectedValue != null && int.TryParse(ListView.SelectedValue.ToString(), out int sv))
                    selectedTaskId = sv;

                dynamic selected = ListView.SelectedItem;

                if (_currentSection == "Courses")
                {
                    var idProp = selected.GetType().GetProperty("IdCourse")?.GetValue(selected);
                    int parsedCourseId = 0;
                    if (idProp != null && int.TryParse(idProp.ToString(), out parsedCourseId))
                    {
                        var studentsOnCourse = _dbContext.StudentCourses
                            .Include(sc => sc.IdStudentNavigation).ThenInclude(s => s.IdUserNavigation)
                            .Where(sc => sc.IdCourse == parsedCourseId)
                            .Select(sc => new
                            {
                                StudentName = sc.IdStudentNavigation.IdUserNavigation.Name + " " + sc.IdStudentNavigation.IdUserNavigation.Surname,
                                sc.IdStudentNavigation.IdUserNavigation.EmailAdress,
                                sc.StartDate,
                                sc.Status
                            })
                            .ToList();

                        ListView.ItemsSource = studentsOnCourse;
                        ListView.DisplayMemberPath = "StudentName";
                        ListView.SelectedValuePath = null;
                        _currentSection = "CourseStudents";
                        return;
                    }
                }

                string title = (selected.GetType().GetProperty("Title")?.GetValue(selected) ??
                                selected.GetType().GetProperty("TaskTitle")?.GetValue(selected) ??
                                selected.GetType().GetProperty("Task")?.GetValue(selected))?.ToString() ?? string.Empty;

                if (!string.IsNullOrEmpty(title) || selectedTaskId != null)
                {
                    if (ListView.SelectedValuePath == "StudentTaskId")
                    {
                        int? stId = null;
                        if (ListView.SelectedValue != null && int.TryParse(ListView.SelectedValue.ToString(), out int svid)) stId = svid;
                        if (stId != null)
                        {
                            _selectedStudentTask = _dbContext.StudentTasks
                                .Include(st => st.IdTaskNavigation)
                                .Include(st => st.IdStudentNavigation).ThenInclude(s => s.IdUserNavigation)
                                .FirstOrDefault(st => st.IdStudentTask == stId.Value && st.IdTaskNavigation.IdTeacher == _teacherId);
                        if (_selectedStudentTask != null)
                        {
                            var header = this.FindName("TaskFormHeader") as TextBlock;
                            if (header != null) header.Text = "Ответ студента";

                            TaskTitleBox.Text = _selectedStudentTask.IdTaskNavigation?.Title ?? "";
                            TaskDescBox.Text = _selectedStudentTask.IdTaskNavigation?.Description ?? "";

                            var respLabel = this.FindName("ResponseLabel") as TextBlock;
                            var respBox = this.FindName("TaskResponseBox") as TextBox;
                            var ratingLabel = this.FindName("RatingLabel") as TextBlock;
                            var ratingBox = this.FindName("TaskRatingBox") as TextBox;
                            var saveRatingBtn = this.FindName("SaveRatingButton") as Button;
                            var primaryBtn = this.FindName("PrimaryActionButton") as Button;

                            if (respLabel != null) respLabel.Visibility = Visibility.Visible;
                            if (respBox != null)
                            {
                                respBox.Visibility = Visibility.Visible;
                                respBox.Text = _selectedStudentTask.StudentSResponse ?? string.Empty;
                            }
                            if (ratingLabel != null) ratingLabel.Visibility = Visibility.Visible;
                            if (ratingBox != null)
                            {
                                ratingBox.Visibility = Visibility.Visible;
                                ratingBox.Text = _selectedStudentTask.Rating?.ToString() ?? string.Empty;
                            }
                            if (saveRatingBtn != null) saveRatingBtn.Visibility = Visibility.Visible;
                            if (primaryBtn != null) primaryBtn.Visibility = Visibility.Collapsed;

                            var courseTitle = _selectedStudentTask.IdTaskNavigation?.IdCourseNavigation?.Title ?? string.Empty;
                            var tc = this.FindName("TaskCourseText") as TextBlock;
                            if (tc != null) tc.Text = courseTitle;

                            TaskForm.Visibility = Visibility.Visible;
                            ListView.Visibility = Visibility.Collapsed;
                        }
                        }
                    }
                    else
                    {
                        if (selectedTaskId != null)
                            _selectedTask = _dbContext.Tasks.FirstOrDefault(t => t.IdTask == selectedTaskId.Value && t.IdTeacher == _teacherId);
                        else
                            _selectedTask = _dbContext.Tasks.FirstOrDefault(t => t.Title == title && t.IdTeacher == _teacherId);

                        if (_selectedTask != null)
                        {
                            TaskTitleBox.Text = _selectedTask.Title;
                            TaskDescBox.Text = _selectedTask.Description;
                            var respLabel2 = this.FindName("ResponseLabel") as TextBlock;
                            var respBox2 = this.FindName("TaskResponseBox") as TextBox;
                            var ratingLabel2 = this.FindName("RatingLabel") as TextBlock;
                            var ratingBox2 = this.FindName("TaskRatingBox") as TextBox;
                            var saveRatingBtn2 = this.FindName("SaveRatingButton") as Button;
                            var primaryBtn2 = this.FindName("PrimaryActionButton") as Button;
                            if (respLabel2 != null) respLabel2.Visibility = Visibility.Collapsed;
                            if (respBox2 != null) { respBox2.Visibility = Visibility.Collapsed; respBox2.Text = string.Empty; }
                            if (ratingLabel2 != null) ratingLabel2.Visibility = Visibility.Collapsed;
                            if (ratingBox2 != null) { ratingBox2.Visibility = Visibility.Collapsed; ratingBox2.Text = string.Empty; }
                            if (saveRatingBtn2 != null) saveRatingBtn2.Visibility = Visibility.Collapsed;
                            if (primaryBtn2 != null) primaryBtn2.Visibility = Visibility.Visible;

                            var course = _dbContext.Courses.FirstOrDefault(c => c.IdCourse == _selectedTask.IdCourse);
                            var tc = this.FindName("TaskCourseText") as TextBlock;
                            if (tc != null) tc.Text = course != null ? course.Title : string.Empty;

                            TaskForm.Visibility = Visibility.Visible;
                            ListView.Visibility = Visibility.Collapsed;
                        }
                    }
                }
            }
        }

        private async void SaveTask_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateTaskInput()) return;

                var courseTitle = (this.FindName("TaskCourseText") as TextBlock)?.Text;
                var course = _dbContext.CourseTeachers
                    .Include(ct => ct.IdCourseNavigation)
                    .Where(ct => ct.IdTeacher == _teacherId)
                    .Select(ct => ct.IdCourseNavigation)
                    .FirstOrDefault(c => c.Title == courseTitle);

                if (course == null)
                {
                    TaskStatusText.Text = "Курс не найден. Укажите корректный курс.";
                    return;
                }

                if (_selectedTask == null)
                {
                    var task = new ModelTask
                    {
                        Title = TaskTitleBox.Text,
                        Description = TaskDescBox.Text,
                        IdCourse = course.IdCourse,
                        IdTeacher = _teacherId
                    };
                    _dbContext.Tasks.Add(task);
                    await _dbContext.SaveChangesAsync();
                    var studentIds = _dbContext.StudentCourses
                        .Where(sc => sc.IdCourse == course.IdCourse && sc.IdStudent != null)
                        .Select(sc => sc.IdStudent.Value)
                        .ToList();
                    var existing = _dbContext.StudentTasks.Where(st => st.IdTask == task.IdTask).Select(st => st.IdStudent).ToHashSet();
                    var toAdd = new System.Collections.Generic.List<StudentTask>();
                    foreach (var sid in studentIds)
                    {
                        if (!existing.Contains(sid))
                        {
                            toAdd.Add(new StudentTask { IdStudent = sid, IdTask = task.IdTask });
                        }
                    }
                    if (toAdd.Count > 0)
                    {
                        _dbContext.StudentTasks.AddRange(toAdd);
                        await _dbContext.SaveChangesAsync();
                    }
                    TaskStatusText.Text = "Задание успешно добавлено!";
                }
                else
                {
                    _selectedTask.Title = TaskTitleBox.Text;
                    _selectedTask.Description = TaskDescBox.Text;
                    _selectedTask.IdCourse = course.IdCourse;
                    await _dbContext.SaveChangesAsync();
                    TaskStatusText.Text = "Задание успешно обновлено!";
                }

                LoadTasks();
                ClearTaskForm();
                _selectedTask = null;
            }
            catch (System.Exception ex)
            {
                TaskStatusText.Text = $"Ошибка при сохранении задания: {ex.Message}";
            }
        }

        private async void UpdateTask_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask != null && ValidateTaskInput())
            {
                _selectedTask.Title = TaskTitleBox.Text;
                _selectedTask.Description = TaskDescBox.Text;
                var courseTitle = (this.FindName("TaskCourseText") as TextBlock)?.Text;
                var course = _dbContext.CourseTeachers
                    .Include(ct => ct.IdCourseNavigation)
                    .Where(ct => ct.IdTeacher == _teacherId)
                    .Select(ct => ct.IdCourseNavigation)
                    .FirstOrDefault(c => c.Title == courseTitle);
                if (course != null)
                {
                    _selectedTask.IdCourse = course.IdCourse;
                }

                await _dbContext.SaveChangesAsync();

                TaskStatusText.Text = "Задание успешно обновлено!";
                LoadTasks();
                ClearTaskForm();
                _selectedTask = null;
            }
        }

        private async void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask != null)
            {
                var result = MessageBox.Show($"Удалить задание '{_selectedTask.Title}'?\nВНИМАНИЕ: Это действие нельзя отменить!",
                    "Подтверждение удаления задания", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var taskToRemove = _dbContext.Tasks.FirstOrDefault(t => t.IdTask == _selectedTask.IdTask && t.IdTeacher == _teacherId);
                        if (taskToRemove == null)
                        {
                            TaskStatusText.Text = "Задание не найдено или уже удалено.";
                            return;
                        }

                        var relatedStudentTasks = _dbContext.StudentTasks.Where(st => st.IdTask == taskToRemove.IdTask).ToList();
                        if (relatedStudentTasks.Count > 0)
                        {
                            _dbContext.StudentTasks.RemoveRange(relatedStudentTasks);
                        }

                        _dbContext.Tasks.Remove(taskToRemove);

                        await _dbContext.SaveChangesAsync();

                        TaskStatusText.Text = "Задание успешно удалено!";
                        LoadTasks();
                        ClearTaskForm();
                        _selectedTask = null;
                        TaskForm.Visibility = Visibility.Collapsed;
                        ListView.Visibility = Visibility.Visible;
                    }
                    catch (System.Exception ex)
                    {
                        TaskStatusText.Text = $"Ошибка при удалении: {ex.Message}";
                    }
                }
            }
            else
            {
                TaskStatusText.Text = "Выберите задание";
            }
        }

        private async void DeleteResponse_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedStudentTask != null)
            {
                if (string.IsNullOrWhiteSpace(_selectedStudentTask.StudentSResponse))
                {
                    TaskStatusText.Text = "Нет ответа для удаления";
                    return;
                }

                var result = MessageBox.Show($"Удалить ответ студента на задание '{_selectedStudentTask.IdTaskNavigation.Title}'?\n\nОтвет студента:\n{_selectedStudentTask.StudentSResponse}",
                    "Подтверждение удаления ответа", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _selectedStudentTask.StudentSResponse = null;
                    _selectedStudentTask.Rating = null;

                    await _dbContext.SaveChangesAsync();

                    TaskStatusText.Text = "Ответ студента успешно удален!";

                    LoadResponses();
                    ClearTaskForm();
                    _selectedStudentTask = null;
                    TaskForm.Visibility = Visibility.Collapsed;
                    ListView.Visibility = Visibility.Visible;
                }
            }
            else if (_selectedTask != null)
            {
                TaskStatusText.Text = "Выберите конкретный ответ студента в разделе 'Ответы студентов'";
            }
            else
            {
                TaskStatusText.Text = "Выберите задание";
            }
        }

        private async void SaveRating_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedStudentTask == null)
                {
                    TaskStatusText.Text = "Сначала выберите ответ студента";
                    return;
                }

                var ratingBox = this.FindName("TaskRatingBox") as TextBox;
                if (ratingBox == null || string.IsNullOrWhiteSpace(ratingBox.Text))
                {
                    TaskStatusText.Text = "Введите оценку (1-10)";
                    return;
                }

                if (int.TryParse(ratingBox.Text, out int rating) && rating >= 1 && rating <= 10)
                {
                    _selectedStudentTask.Rating = rating;
                    await _dbContext.SaveChangesAsync();
                    TaskStatusText.Text = "Оценка сохранена!";
                    LoadResponses();
                    ClearTaskForm();
                    _selectedStudentTask = null;
                }
                else
                {
                    TaskStatusText.Text = "Оценка должна быть числом от 1 до 10";
                }
            }
            catch (System.Exception ex)
            {
                TaskStatusText.Text = $"Ошибка при сохранении оценки: {ex.Message}";
            }
        }


        private void CancelTask_Click(object sender, RoutedEventArgs e)
        {
            ClearTaskForm();
            _selectedTask = null;
            TaskForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;
        }

        private bool ValidateTaskInput()
        {
            if (string.IsNullOrWhiteSpace(TaskTitleBox.Text))
            {
                TaskStatusText.Text = "Введите название задания";
                return false;
            }
            if (string.IsNullOrWhiteSpace(TaskDescBox.Text))
            {
                TaskStatusText.Text = "Введите описание задания";
                return false;
            }
            var courseText = (this.FindName("TaskCourseText") as TextBlock)?.Text;
            if (string.IsNullOrWhiteSpace(courseText))
            {
                TaskStatusText.Text = "Укажите курс";
                return false;
            }
            return true;
        }

        private void ClearTaskForm()
        {
            TaskTitleBox.Text = "";
            TaskDescBox.Text = "";
            TaskStatusText.Text = "";

            var header = this.FindName("TaskFormHeader") as TextBlock;
            if (header != null) header.Text = "Редактирование задания";

            var respLabel = this.FindName("ResponseLabel") as TextBlock;
            var respBox = this.FindName("TaskResponseBox") as TextBox;
            var ratingLabel = this.FindName("RatingLabel") as TextBlock;
            var ratingBox = this.FindName("TaskRatingBox") as TextBox;
            var saveRatingBtn = this.FindName("SaveRatingButton") as Button;
            var primaryBtn = this.FindName("PrimaryActionButton") as Button;
            if (respLabel != null) respLabel.Visibility = Visibility.Collapsed;
            if (respBox != null) { respBox.Visibility = Visibility.Collapsed; respBox.Text = string.Empty; }
            if (ratingLabel != null) ratingLabel.Visibility = Visibility.Collapsed;
            if (ratingBox != null) { ratingBox.Visibility = Visibility.Collapsed; ratingBox.Text = string.Empty; }
            if (saveRatingBtn != null) saveRatingBtn.Visibility = Visibility.Collapsed;
            if (primaryBtn != null) primaryBtn.Visibility = Visibility.Visible;
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            AuthService.Logout();
            _dbContext.Dispose();
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateTo(new LoginView());
        }
    }
}