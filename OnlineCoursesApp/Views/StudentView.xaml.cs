using ModelTask = OnlineCoursesApp.Models.Task;
using Microsoft.EntityFrameworkCore;
using OnlineCoursesApp.Models;
using OnlineCoursesApp.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OnlineCoursesApp.Views
{
    public partial class StudentView : Page
    {
        private readonly OnlineCoursesContext _dbContext;
        private StudentTask? _selectedStudentTask;
        private int _studentId;
        private string _currentSection = "Tasks";

        public StudentView()
        {
            InitializeComponent();
            LoadLogo();
            _dbContext = new OnlineCoursesContext();
            DataContext = AuthService.CurrentUser;
            LoadStudentId();
            LoadCoursesFilter();
            LoadTasks();
        }

        private void HighlightActiveSection(string section)
        {
            var btnTasks = this.FindName("BtnShowTasks") as Button;
            var btnCourses = this.FindName("BtnShowCourses") as Button;
            var btnAvail = this.FindName("BtnShowAvailableCourses") as Button;

            var normal = (System.Windows.Media.Brush)FindResource("SecondaryBrush");
            var active = (System.Windows.Media.Brush)FindResource("AccentBrush");

            if (btnTasks != null) btnTasks.Background = normal;
            if (btnCourses != null) btnCourses.Background = normal;
            if (btnAvail != null) btnAvail.Background = normal;

            if (section == "Tasks" && btnTasks != null) btnTasks.Background = active;
            if (section == "Courses" && btnCourses != null) btnCourses.Background = active;
            if (section == "AvailableCourses" && btnAvail != null) btnAvail.Background = active;
        }

        private void CourseFilterBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var cb = this.FindName("CourseFilterBox") as ComboBox;
            if (cb != null && cb.SelectedValue != null && int.TryParse(cb.SelectedValue.ToString(), out int cid))
            {
                LoadTasks(cid);
            }
            else
            {
                LoadTasks();
            }
        }

        private void ShowAvailableCourses_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _currentSection = "AvailableCourses";
                var enrolled = _dbContext.StudentCourses.Where(sc => sc.IdStudent == _studentId).Select(sc => sc.IdCourse).ToList();
                var available = _dbContext.Courses
                    .Where(c => !enrolled.Contains(c.IdCourse))
                    .Select(c => new { c.IdCourse, c.Title, c.Description, c.Category })
                    .ToList();

                ListView.SelectedValuePath = "IdCourse";
                ListView.ItemsSource = available;
                TaskResponseForm.Visibility = Visibility.Collapsed;
                ListView.Visibility = Visibility.Visible;
                var cb = this.FindName("CourseFilterBox") as ComboBox;
                if (cb != null) cb.Visibility = Visibility.Collapsed;
                HighlightActiveSection("AvailableCourses");
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ShowAvailableCourses_Click error: {ex}");
                var status = this.FindName("TaskStatusText") as TextBlock;
                if (status != null)
                    status.Text = "Ошибка при загрузке доступных курсов";
            }
        }

        private void LoadCoursesFilter()
        {
            var courses = _dbContext.StudentCourses
                .Include(sc => sc.IdCourseNavigation)
                .Where(sc => sc.IdStudent == _studentId)
                .Select(sc => sc.IdCourseNavigation)
                .ToList();

            var cb = this.FindName("CourseFilterBox") as ComboBox;
            if (cb != null)
            {
                cb.DisplayMemberPath = "Title";
                cb.SelectedValuePath = "IdCourse";
                var items = new System.Collections.Generic.List<object>();
                items.Add(new { Title = "Все курсы", IdCourse = (int?)null });
                items.AddRange(courses);
                cb.ItemsSource = items;
                cb.SelectedIndex = 0;
            }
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

        private void LoadStudentId()
        {
            var currentUserId = AuthService.CurrentUser != null ? AuthService.CurrentUser.IdUser : 0;
            var student = _dbContext.Students.FirstOrDefault(s => s.IdUser == currentUserId);
            if (student != null)
            {
                _studentId = student.IdStudent;
            }
        }

        private void LoadTasks(int? courseId = null)
        {
            var enrolledCourseIds = _dbContext.StudentCourses.Where(sc => sc.IdStudent == _studentId).Select(sc => sc.IdCourse).ToList();
            var existingTaskIds = _dbContext.StudentTasks.Where(st => st.IdStudent == _studentId).Select(st => st.IdTask).ToList();
            var tasksToAdd = _dbContext.Tasks.Where(t => enrolledCourseIds.Contains(t.IdCourse) && !existingTaskIds.Contains(t.IdTask)).Select(t => new Models.StudentTask { IdStudent = _studentId, IdTask = t.IdTask }).ToList();
            if (tasksToAdd.Count > 0)
            {
                _dbContext.StudentTasks.AddRange(tasksToAdd);
                _dbContext.SaveChanges();
            }

            var tasksQuery = _dbContext.StudentTasks
                .Include(st => st.IdTaskNavigation)
                    .ThenInclude(t => t != null ? t.IdCourseNavigation : null)
                .Where(st => st.IdStudent == _studentId)
                .AsQueryable();

            if (courseId != null)
            {
                tasksQuery = tasksQuery.Where(st => st.IdTaskNavigation != null && st.IdTaskNavigation.IdCourse == courseId.Value);
            }

            var tasks = tasksQuery
                .Select(st => new
                {
                    Title = st.IdTaskNavigation != null ? st.IdTaskNavigation.Title : "",
                    Description = st.IdTaskNavigation != null ? st.IdTaskNavigation.Description : "",
                    CourseTitle = st.IdTaskNavigation != null && st.IdTaskNavigation.IdCourseNavigation != null ?
                        st.IdTaskNavigation.IdCourseNavigation.Title : "",
                    MyResponse = st.StudentSResponse ?? "",
                    Rating = st.Rating != null ? st.Rating.ToString() : "Не оценено",
                    StudentTaskId = st.IdStudentTask
                })
                .ToList();

            ListView.ItemsSource = tasks;
            TaskResponseForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;

        }

        private void LoadCourses()
        {
            var courses = _dbContext.StudentCourses
                .Include(sc => sc.IdCourseNavigation)
                .Where(sc => sc.IdStudent == _studentId)
                .Select(sc => new
                {
                    sc.IdCourseNavigation.Title,
                    sc.IdCourseNavigation.Description,
                    sc.IdCourseNavigation.Category,
                    Cost = sc.IdCourseNavigation.Cost.ToString("C"),
                    sc.StartDate,
                    sc.Status,
                    CompletionDate = sc.ComplitionDate != null ? sc.ComplitionDate.Value.ToString("yyyy-MM-dd") : "В процессе"
                })
                .ToList();

            ListView.ItemsSource = courses;
            TaskResponseForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;
        }

        private void ShowTasks_Click(object sender, RoutedEventArgs e)
        {
            _currentSection = "Tasks";
            ListView.SelectedValuePath = "StudentTaskId";
            var cb = this.FindName("CourseFilterBox") as ComboBox;
            if (cb != null) cb.Visibility = Visibility.Visible;
            HighlightActiveSection("Tasks");
            LoadTasks();
        }

        private void ShowCourses_Click(object sender, RoutedEventArgs e)
        {
            _currentSection = "Courses";
            ListView.SelectedValuePath = null;
            var cb = this.FindName("CourseFilterBox") as ComboBox;
            if (cb != null) cb.Visibility = Visibility.Collapsed;
            HighlightActiveSection("Courses");
            LoadCourses();
        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListView.SelectedItem == null) return;

            try
            {
                int? studentTaskId = null;
                int sv;
                if (ListView.SelectedValue != null && int.TryParse(ListView.SelectedValue.ToString(), out sv))
                    studentTaskId = sv;

                if (_currentSection == "AvailableCourses")
                {
                    dynamic sel = ListView.SelectedItem;
                    var idProp = sel?.GetType().GetProperty("IdCourse")?.GetValue(sel);
                    string idStr = idProp != null ? idProp.ToString() : null;
                    if (!string.IsNullOrEmpty(idStr) && int.TryParse(idStr, out int courseId))
                    {
                        var course = _dbContext.Courses.FirstOrDefault(c => c.IdCourse == courseId);
                        if (course != null)
                        {
                            var headerBlk = this.FindName("DetailHeader") as TextBlock;
                            if (headerBlk != null) headerBlk.Text = "Информация о курсе";

                            SelectedTaskTitle.Text = course.Title;
                            SelectedTaskDesc.Text = course.Description;

                            var courseInfoText = this.FindName("CourseInfoText") as TextBlock;
                            var courseBox = this.FindName("CourseInfoBox") as Border;
                            if (courseInfoText != null) courseInfoText.Text = $"Категория: {course.Category}\nСтоимость: {course.Cost:C}";
                            if (courseBox != null) courseBox.Visibility = Visibility.Visible;

                            var respBox = this.FindName("StudentResponseBox") as TextBox;
                            if (respBox != null) respBox.Visibility = Visibility.Collapsed;

                            var submitBtnLocal = this.FindName("SubmitButton") as Button;
                            if (submitBtnLocal != null) submitBtnLocal.Visibility = Visibility.Collapsed;

                            var enrollBtnLocal = this.FindName("EnrollButton") as Button;
                            if (enrollBtnLocal != null) enrollBtnLocal.Visibility = Visibility.Visible;

                            var currentText = this.FindName("CurrentResponseText") as TextBlock;
                            if (currentText != null) currentText.Text = "";

                            TaskResponseForm.Visibility = Visibility.Visible;
                            ListView.Visibility = Visibility.Collapsed;
                        }
                    }
                    return;
                }

                StudentTask stEntity = null;
                if (studentTaskId != null)
                {
                    stEntity = _dbContext.StudentTasks
                        .Include(st => st.IdTaskNavigation)
                        .FirstOrDefault(st => st.IdStudentTask == studentTaskId.Value && st.IdStudent == _studentId);
                }
                else
                {
                    dynamic selected = ListView.SelectedItem;
                    var titleObj = selected.GetType().GetProperty("Title")?.GetValue(selected);
                    string title = titleObj != null ? titleObj.ToString() : string.Empty;
                    if (!string.IsNullOrEmpty(title))
                    {
                        stEntity = _dbContext.StudentTasks
                            .Include(st => st.IdTaskNavigation)
                            .FirstOrDefault(st => st.IdStudent == _studentId && st.IdTaskNavigation != null && st.IdTaskNavigation.Title == title);
                    }
                }

                if (stEntity == null)
                {
                    TaskStatusText.Text = "Не удалось загрузить задание для просмотра.";
                    return;
                }

                _selectedStudentTask = stEntity;
                var taskNav = _selectedStudentTask.IdTaskNavigation;
                var headerBlk2 = this.FindName("DetailHeader") as TextBlock;
                if (headerBlk2 != null) headerBlk2.Text = "Детали задания";

                SelectedTaskTitle.Text = taskNav != null ? taskNav.Title : "[нет заголовка]";
                SelectedTaskDesc.Text = taskNav != null ? taskNav.Description : "[нет описания]";

                var courseBox2 = this.FindName("CourseInfoBox") as Border;
                if (courseBox2 != null) courseBox2.Visibility = Visibility.Collapsed;

                var respBox2 = this.FindName("StudentResponseBox") as TextBox;
                if (respBox2 != null)
                {
                    respBox2.Visibility = Visibility.Visible;
                    respBox2.Text = _selectedStudentTask.StudentSResponse ?? string.Empty;
                    bool graded = _selectedStudentTask.Rating != null;
                    respBox2.IsReadOnly = graded;
                    respBox2.Background = graded ? System.Windows.Media.Brushes.LightGray : System.Windows.Media.Brushes.White;
                }
                var submitBtnLocal2 = this.FindName("SubmitButton") as Button;
                if (submitBtnLocal2 != null)
                {
                    bool graded = _selectedStudentTask.Rating != null;
                    submitBtnLocal2.Visibility = graded ? Visibility.Collapsed : Visibility.Visible;
                }

                var enrollBtnLocal2 = this.FindName("EnrollButton") as Button;
                if (enrollBtnLocal2 != null) enrollBtnLocal2.Visibility = Visibility.Collapsed;

                var studentRating = this.FindName("StudentRatingText") as TextBlock;
                var currentText2 = this.FindName("CurrentResponseText") as TextBlock;
                if (studentRating != null && currentText2 != null)
                {
                    if (_selectedStudentTask.Rating != null)
                    {
                        studentRating.Text = $"Оценка: {_selectedStudentTask.Rating}";
                        studentRating.Visibility = Visibility.Visible;
                        currentText2.Text = string.Empty;
                    }
                    else
                    {
                        studentRating.Visibility = Visibility.Collapsed;
                        currentText2.Text = !string.IsNullOrEmpty(_selectedStudentTask.StudentSResponse)
                            ? "Текущий ответ сохранен. Вы можете его изменить." : "Ответ еще не отправлен.";
                    }
                }

                TaskResponseForm.Visibility = Visibility.Visible;
                ListView.Visibility = Visibility.Collapsed;
            }
            catch (System.Exception ex)
            {
                TaskStatusText.Text = $"Ошибка при загрузке задания: {ex.Message}";
            }
        }

        private async void SubmitResponse_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedStudentTask == null)
                {
                    TaskStatusText.Text = "Сначала выберите задание";
                    return;
                }

                string response = StudentResponseBox.Text;

                if (string.IsNullOrWhiteSpace(response))
                {
                    TaskStatusText.Text = "Введите ответ на задание";
                    return;
                }

                var st = await _dbContext.StudentTasks.FindAsync(_selectedStudentTask.IdStudentTask);
                if (st == null)
                {
                    TaskStatusText.Text = "Запись задания не найдена в базе.";
                    return;
                }
                if (st.Rating != null)
                {
                    TaskStatusText.Text = "Нельзя редактировать ответ после выставления оценки";
                    return;
                }

                st.StudentSResponse = response;
                await _dbContext.SaveChangesAsync();

                TaskStatusText.Text = "Ответ успешно отправлен! Преподаватель проверит его.";
                LoadTasks();
                ClearResponseForm();
            }
            catch (System.Exception ex)
            {
                TaskStatusText.Text = $"Ошибка при отправке ответа: {ex.Message}";
            }
        }

        private void Enroll_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var title = SelectedTaskTitle.Text;
                var course = _dbContext.Courses.FirstOrDefault(c => c.Title == title);
                if (course == null)
                {
                    TaskStatusText.Text = "Курс не найден";
                    return;
                }

                var exists = _dbContext.StudentCourses.Any(sc => sc.IdStudent == _studentId && sc.IdCourse == course.IdCourse);
                if (exists)
                {
                    TaskStatusText.Text = "Вы уже записаны на этот курс";
                    return;
                }

                var scEntry = new StudentCourse { IdStudent = _studentId, IdCourse = course.IdCourse, StartDate = DateOnly.FromDateTime(System.DateTime.Now), Status = "В процессе" };
                _dbContext.StudentCourses.Add(scEntry);
                _dbContext.SaveChanges();

                TaskStatusText.Text = "Вы успешно записаны на курс.";
                var enrollBtn = this.FindName("EnrollButton") as Button;
                if (enrollBtn != null) enrollBtn.Visibility = Visibility.Collapsed;
                LoadCoursesFilter();
                LoadTasks();
                TaskResponseForm.Visibility = Visibility.Collapsed;
                ListView.Visibility = Visibility.Visible;
            }
            catch (System.Exception ex)
            {
                TaskStatusText.Text = $"Ошибка при записи: {ex.Message}";
            }
        }

        private void CancelResponse_Click(object sender, RoutedEventArgs e)
        {
            ClearResponseForm();
            _selectedStudentTask = null;
            TaskResponseForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;
        }

        private void ClearResponseForm()
        {
            SelectedTaskTitle.Text = "";
            SelectedTaskDesc.Text = "";
            StudentResponseBox.Text = "";
            CurrentResponseText.Text = "";
            TaskStatusText.Text = "";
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