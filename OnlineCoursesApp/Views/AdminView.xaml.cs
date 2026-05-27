using Microsoft.EntityFrameworkCore;
using OnlineCoursesApp.Models;
using OnlineCoursesApp.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OnlineCoursesApp.Views
{
    public partial class AdminView : Page
    {
        private readonly OnlineCoursesContext _dbContext;
        private Course? _selectedCourse;
        private string _currentSection = "Courses";

        public AdminView()
        {
            InitializeComponent();
            LoadLogo();
            _dbContext = new OnlineCoursesContext();
            DataContext = AuthService.CurrentUser;
            LoadCourses();
        }

        private async void AssignTeacherToCourse_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var emailTxt = this.FindName("TeacherEmailText") as TextBlock;
                if (emailTxt == null) return;
                string email = emailTxt.Text;
                var user = _dbContext.Users.FirstOrDefault(u => u.EmailAdress == email);
                if (user == null)
                {
                    var tst = this.FindName("TeacherStatusText") as TextBlock;
                    if (tst != null) tst.Text = "Пользователь не найден";
                    return;
                }
                var teacher = _dbContext.Teachers.FirstOrDefault(t => t.IdUser == user.IdUser);
                if (teacher == null) { var tst = this.FindName("TeacherStatusText") as TextBlock; if (tst != null) tst.Text = "Преподаватель не найден"; return; }

                var combo = this.FindName("AllCoursesBoxForTeacher") as ComboBox;
                if (combo == null || combo.SelectedItem == null) return;
                var course = combo.SelectedItem as Course;
                if (course == null) return;

                var exists = _dbContext.CourseTeachers.Any(ct => ct.IdCourse == course.IdCourse && ct.IdTeacher == teacher.IdTeacher);
                if (exists)
                {
                    var tst = this.FindName("TeacherStatusText") as TextBlock; if (tst != null) tst.Text = "Преподаватель уже назначен на этот курс"; return;
                }

                var ctEntry = new CourseTeacher { IdCourse = course.IdCourse, IdTeacher = teacher.IdTeacher };
                _dbContext.CourseTeachers.Add(ctEntry);
                await _dbContext.SaveChangesAsync();

                var tst2 = this.FindName("TeacherStatusText") as TextBlock; if (tst2 != null) tst2.Text = "Назначение успешно";
                
                ShowTeachers_Click(null, null);
                LoadTeachers();
            }
            catch (Exception ex)
            {
                var tst = this.FindName("TeacherStatusText") as TextBlock; if (tst != null) tst.Text = ex.Message;
            }
        }

        private async void RemoveAssignment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var emailTxt = this.FindName("TeacherEmailText") as TextBlock;
                var list = this.FindName("TeacherCoursesList") as ListBox;
                if (emailTxt == null || list == null || list.SelectedItem == null) return;
                string email = emailTxt.Text;
                var user = _dbContext.Users.FirstOrDefault(u => u.EmailAdress == email);
                if (user == null) return;
                var teacher = _dbContext.Teachers.FirstOrDefault(t => t.IdUser == user.IdUser);
                if (teacher == null) return;

                string courseTitle = list.SelectedItem.ToString();
                var course = _dbContext.Courses.FirstOrDefault(c => c.Title == courseTitle);
                if (course == null) return;

                var ct = _dbContext.CourseTeachers.FirstOrDefault(x => x.IdCourse == course.IdCourse && x.IdTeacher == teacher.IdTeacher);
                if (ct != null)
                {
                    _dbContext.CourseTeachers.Remove(ct);
                    await _dbContext.SaveChangesAsync();
                    var tst = this.FindName("TeacherStatusText") as TextBlock; if (tst != null) tst.Text = "Назначение удалено";
                    ShowTeachers_Click(null, null);
                    LoadTeachers();
                }
            }
            catch (Exception ex)
            {
                var tst = this.FindName("TeacherStatusText") as TextBlock; if (tst != null) tst.Text = ex.Message;
            }
        }

        private async void PromoteStudent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var emailTxt = this.FindName("StudentEmailText") as TextBlock;
                if (emailTxt == null) return;
                string email = emailTxt.Text;
                var user = _dbContext.Users.FirstOrDefault(u => u.EmailAdress == email);
                if (user == null)
                {
                    var st = this.FindName("StudentStatusText") as TextBlock; if (st != null) st.Text = "Пользователь не найден"; return;
                }

                var exists = _dbContext.Teachers.Any(t => t.IdUser == user.IdUser);
                if (exists)
                {
                    var st = this.FindName("StudentStatusText") as TextBlock; if (st != null) st.Text = "Пользователь уже преподаватель"; return;
                }

                var teacher = new Teacher { IdUser = user.IdUser };
                _dbContext.Teachers.Add(teacher);
                await _dbContext.SaveChangesAsync();

                var st2 = this.FindName("StudentStatusText") as TextBlock; if (st2 != null) st2.Text = "Пользователь повышен до преподавателя";
                LoadTeachers();
                LoadStudents();
            }
            catch (Exception ex)
            {
                var st = this.FindName("StudentStatusText") as TextBlock; if (st != null) st.Text = ex.Message;
            }
        }

        private void HighlightActiveSection(string section)
        {
            var btnCourses = this.FindName("BtnCourses") as Button;
            var btnTeachers = this.FindName("BtnTeachers") as Button;
            var btnStudents = this.FindName("BtnStudents") as Button;

            var normal = (System.Windows.Media.Brush)FindResource("SecondaryBrush");
            var active = (System.Windows.Media.Brush)FindResource("AccentBrush");

            if (btnCourses != null) btnCourses.Background = normal;
            if (btnTeachers != null) btnTeachers.Background = normal;
            if (btnStudents != null) btnStudents.Background = normal;

            if (section == "Courses" && btnCourses != null) btnCourses.Background = active;
            if (section == "Teachers" && btnTeachers != null) btnTeachers.Background = active;
            if (section == "Students" && btnStudents != null) btnStudents.Background = active;
        }

        private void LoadLogo()
        {
            try
            {
                var baseDir = System.AppDomain.CurrentDomain.BaseDirectory;
                var jpg = System.IO.Path.Combine(baseDir, "Resources", "logo.jpg");
                var png = System.IO.Path.Combine(baseDir, "Resources", "logo.png");
                var ico = System.IO.Path.Combine(baseDir, "Resources", "logo.ico");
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

        private void LoadCourses()
        {
            _currentSection = "Courses";
            var courses = _dbContext.Courses.ToList();
            ListView.ItemsSource = courses;
            ListView.DisplayMemberPath = "Title";
            CourseForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;
            if (AddCourseButton != null) AddCourseButton.Visibility = Visibility.Visible;
            HighlightActiveSection("Courses");
        }

        private void LoadTeachers()
        {
            _currentSection = "Teachers";
            HighlightActiveSection("Teachers");
            var teachers = _dbContext.Teachers
                .Include(t => t.IdUserNavigation)
                .Where(t => (t.IdUserNavigation.Name + " " + t.IdUserNavigation.Surname) != "Андрей Малышев")
                .Select(t => new
                {
                    IdTeacher = t.IdTeacher,
                    Name = t.IdUserNavigation.Name + " " + t.IdUserNavigation.Surname,
                    Email = t.IdUserNavigation.EmailAdress
                })
                .ToList();

            ListView.ItemsSource = teachers;
            ListView.DisplayMemberPath = "Name";
            CourseForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;
            if (AddCourseButton != null) AddCourseButton.Visibility = Visibility.Collapsed;
        }

        private void LoadStudents()
        {
            _currentSection = "Students";
            var students = _dbContext.Students
                .Include(s => s.IdUserNavigation)
                .Where(s => (s.IdUserNavigation.Name + " " + s.IdUserNavigation.Surname) != "Андрей Малышев")
                .Select(s => new
                {
                    IdStudent = s.IdStudent,
                    IdUser = s.IdUser,
                    Name = s.IdUserNavigation.Name + " " + s.IdUserNavigation.Surname,
                    Email = s.IdUserNavigation.EmailAdress
                })
                .ToList();

            HighlightActiveSection("Students");

            ListView.ItemsSource = students;
            ListView.DisplayMemberPath = "Name";
            CourseForm.Visibility = Visibility.Collapsed;
            ListView.Visibility = Visibility.Visible;
            if (AddCourseButton != null) AddCourseButton.Visibility = Visibility.Collapsed;
        }

        private void ShowCourses_Click(object sender, RoutedEventArgs e) => LoadCourses();
        private void ShowTeachers_Click(object sender, RoutedEventArgs e) => LoadTeachers();
        private void ShowStudents_Click(object sender, RoutedEventArgs e) => LoadStudents();

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_currentSection == "Courses")
            {
                if (ListView.SelectedItem is Course course)
                {
                    _selectedCourse = course;
                    CourseTitleBox.Text = _selectedCourse.Title;
                    CourseDescBox.Text = _selectedCourse.Description;
                    CourseCategoryBox.Text = _selectedCourse.Category;
                    CourseCostBox.Text = _selectedCourse.Cost.ToString();
                    CourseStatusText.Text = "";
                    CourseStatusText.Foreground = new SolidColorBrush(Colors.Green);

                    FormTitle.Text = "Редактирование курса";
                    CourseForm.Visibility = Visibility.Visible;
                    TeacherForm.Visibility = Visibility.Collapsed;
                    StudentForm.Visibility = Visibility.Collapsed;
                    ListView.Visibility = Visibility.Collapsed;
                    if (AddCourseButton != null) AddCourseButton.Visibility = Visibility.Collapsed;
                }
                return;
            }

            if (_currentSection == "Teachers")
            {
                dynamic sel = ListView.SelectedItem;
                if (sel == null) return;
                int idTeacher = 0;
                try { idTeacher = (int)sel.IdTeacher; } catch { return; }

                var teacher = _dbContext.Teachers.Include(t => t.IdUserNavigation).FirstOrDefault(t => t.IdTeacher == idTeacher);
                if (teacher == null) return;

                var tname = this.FindName("TeacherNameText") as TextBlock;
                var temail = this.FindName("TeacherEmailText") as TextBlock;
                if (tname != null) tname.Text = teacher.IdUserNavigation.Name + " " + teacher.IdUserNavigation.Surname;
                if (temail != null) temail.Text = teacher.IdUserNavigation.EmailAdress;

                var assigned = _dbContext.CourseTeachers.Include(ct => ct.IdCourseNavigation).Where(ct => ct.IdTeacher == teacher.IdTeacher).Select(ct => ct.IdCourseNavigation).ToList();
                var list = this.FindName("TeacherCoursesList") as ListBox;
                if (list != null) list.ItemsSource = assigned.Select(c => c.Title).ToList();

                var allCourses = _dbContext.Courses.ToList();
                var combo = this.FindName("AllCoursesBoxForTeacher") as ComboBox;
                if (combo != null)
                {
                    var available = allCourses.Where(c => !assigned.Any(a => a.IdCourse == c.IdCourse)).ToList();
                    combo.ItemsSource = available;
                    combo.SelectedIndex = available.Count > 0 ? 0 : -1;
                }

                TeacherForm.Visibility = Visibility.Visible;
                CourseForm.Visibility = Visibility.Collapsed;
                StudentForm.Visibility = Visibility.Collapsed;
                ListView.Visibility = Visibility.Collapsed;
                return;
            }

            if (_currentSection == "Students")
            {
                dynamic sel = ListView.SelectedItem;
                if (sel == null) return;
                int idStudent = 0;
                int idUser = 0;
                try { idStudent = (int)sel.IdStudent; idUser = (int)sel.IdUser; } catch { return; }

                var student = _dbContext.Students.Include(s => s.IdUserNavigation).FirstOrDefault(s => s.IdStudent == idStudent);
                if (student == null) return;

                var sname = this.FindName("StudentNameText") as TextBlock;
                var semail = this.FindName("StudentEmailText") as TextBlock;
                if (sname != null) sname.Text = student.IdUserNavigation.Name + " " + student.IdUserNavigation.Surname;
                if (semail != null) semail.Text = student.IdUserNavigation.EmailAdress;

                StudentForm.Visibility = Visibility.Visible;
                CourseForm.Visibility = Visibility.Collapsed;
                TeacherForm.Visibility = Visibility.Collapsed;
                ListView.Visibility = Visibility.Collapsed;
                return;
            }
        }

        private void AddCourseButton_Click(object sender, RoutedEventArgs e)
        {
            _selectedCourse = null;
            ClearCourseForm();
            FormTitle.Text = "Добавление курса";
            CourseStatusText.Text = "";
            CourseForm.Visibility = Visibility.Visible;
            ListView.Visibility = Visibility.Collapsed;
            if (AddCourseButton != null) AddCourseButton.Visibility = Visibility.Collapsed;
        }

        private async void AddCourse_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateCourseInput()) return;

            var course = new Course
            {
                Title = CourseTitleBox.Text.Trim(),
                Description = CourseDescBox.Text.Trim(),
                Category = CourseCategoryBox.Text.Trim(),
                Cost = decimal.Parse(CourseCostBox.Text)
            };

            _dbContext.Courses.Add(course);
            await _dbContext.SaveChangesAsync();

            ShowStatus("Курс успешно добавлен!", Colors.Green);
            LoadCourses();
            ClearCourseForm();
        }

        private async void UpdateCourse_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCourse == null)
            {
                ShowStatus("Сначала выберите курс из списка", Colors.OrangeRed);
                return;
            }
            if (!ValidateCourseInput()) return;

            _selectedCourse.Title = CourseTitleBox.Text.Trim();
            _selectedCourse.Description = CourseDescBox.Text.Trim();
            _selectedCourse.Category = CourseCategoryBox.Text.Trim();
            _selectedCourse.Cost = decimal.Parse(CourseCostBox.Text);

            await _dbContext.SaveChangesAsync();

            ShowStatus("Курс успешно обновлён!", Colors.Green);
            LoadCourses();
            ClearCourseForm();
            _selectedCourse = null;
        }

        private async void DeleteCourse_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCourse == null)
            {
                ShowStatus("Сначала выберите курс из списка", Colors.OrangeRed);
                return;
            }

            var result = MessageBox.Show($"Удалить курс '{_selectedCourse.Title}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var courseId = _selectedCourse.IdCourse;

                    var studentCourses = _dbContext.StudentCourses.Where(sc => sc.IdCourse == courseId).ToList();
                    if (studentCourses.Count > 0)
                        _dbContext.StudentCourses.RemoveRange(studentCourses);

                    var courseTeachers = _dbContext.CourseTeachers.Where(ct => ct.IdCourse == courseId).ToList();
                    if (courseTeachers.Count > 0)
                        _dbContext.CourseTeachers.RemoveRange(courseTeachers);

                    var tasks = _dbContext.Tasks.Where(t => t.IdCourse == courseId).ToList();
                    foreach (var t in tasks)
                    {
                        var relatedStudentTasks = _dbContext.StudentTasks.Where(st => st.IdTask == t.IdTask).ToList();
                        if (relatedStudentTasks.Count > 0)
                            _dbContext.StudentTasks.RemoveRange(relatedStudentTasks);
                    }
                    if (tasks.Count > 0)
                        _dbContext.Tasks.RemoveRange(tasks);

                    _dbContext.Courses.Remove(_selectedCourse);
                    await _dbContext.SaveChangesAsync();

                    ShowStatus("Курс успешно удалён!", Colors.Green);
                    LoadCourses();
                    ClearCourseForm();
                    _selectedCourse = null;
                    CourseForm.Visibility = Visibility.Collapsed;
                    ListView.Visibility = Visibility.Visible;
                }
                catch (Exception ex)
                {
                    ShowStatus($"Ошибка удаления: {ex.Message}", Colors.Red);
                }
            }
        }

        private void CancelCourse_Click(object sender, RoutedEventArgs e)
        {
            ClearCourseForm();
            _selectedCourse = null;

            if (CourseForm != null) CourseForm.Visibility = Visibility.Collapsed;
            if (TeacherForm != null) TeacherForm.Visibility = Visibility.Collapsed;
            if (StudentForm != null) StudentForm.Visibility = Visibility.Collapsed;

            if (ListView != null) ListView.Visibility = Visibility.Visible;

            switch (_currentSection)
            {
                case "Courses":
                    LoadCourses();
                    break;
                case "Teachers":
                    LoadTeachers();
                    break;
                case "Students":
                    LoadStudents();
                    break;
                default:
                    LoadCourses();
                    break;
            }
        }
        private bool ValidateCourseInput()
        {
            if (string.IsNullOrWhiteSpace(CourseTitleBox.Text))
            {
                ShowStatus("Введите название курса", Colors.OrangeRed);
                return false;
            }
            if (string.IsNullOrWhiteSpace(CourseCategoryBox.Text))
            {
                ShowStatus("Введите категорию", Colors.OrangeRed);
                return false;
            }
            if (!decimal.TryParse(CourseCostBox.Text, out _))
            {
                ShowStatus("Введите корректную стоимость (число)", Colors.OrangeRed);
                return false;
            }
            return true;
        }

        private void ClearCourseForm()
        {
            CourseTitleBox.Text = "";
            CourseDescBox.Text = "";
            CourseCategoryBox.Text = "";
            CourseCostBox.Text = "";
        }

        private void ShowStatus(string message, Color color)
        {
            CourseStatusText.Text = message;
            CourseStatusText.Foreground = new SolidColorBrush(color);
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
