using Microsoft.EntityFrameworkCore;
using OnlineCoursesApp.Models;
using OnlineCoursesApp.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace OnlineCoursesApp.Views
{
    public partial class LoginView : Page
    {
        public LoginView()
        {
            InitializeComponent();
            UpdateEmailPlaceholderVisibility();
            UpdatePasswordPlaceholderVisibility();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadLogo();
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
                if (path != null)
                {
                    var img = this.FindName("TopLogoImage") as System.Windows.Controls.Image;
                    if (img != null)
                    {
                        img.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(path));
                    }
                }
            }
            catch { }
        }

        private void EmailBox_GotFocus(object sender, RoutedEventArgs e)
        {
            EmailPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
        {
            UpdateEmailPlaceholderVisibility();
        }

        private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateEmailPlaceholderVisibility();
        }

        private void UpdateEmailPlaceholderVisibility()
        {
            if (string.IsNullOrWhiteSpace(EmailBox.Text))
                EmailPlaceholder.Visibility = Visibility.Visible;
            else
                EmailPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void PasswordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            PasswordPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e)
        {
            UpdatePasswordPlaceholderVisibility();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdatePasswordPlaceholderVisibility();
        }

        private void UpdatePasswordPlaceholderVisibility()
        {
            if (string.IsNullOrEmpty(PasswordBox.Password))
                PasswordPlaceholder.Visibility = Visibility.Visible;
            else
                PasswordPlaceholder.Visibility = Visibility.Collapsed;
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите email и пароль");
                return;
            }
            if (email == "ftyr@yandex.ru" && password == "123Fter!456")
            {
                var adminUser = new User
                {
                    IdUser = 0,
                    Name = "Admin",
                    Surname = "",
                    EmailAdress = email,
                    Password = password
                };
                AuthService.CurrentUser = adminUser;
                AuthService.Role = "Admin";
                NavigateToRoleView();
                return;
            }

            try
            {
                using var db = new OnlineCoursesContext();
                var user = await db.Users
                    .FirstOrDefaultAsync(u => u.EmailAdress == email && u.Password == password);

                if (user != null)
                {
                    AuthService.CurrentUser = user;

                    var isStudent = await db.Students.AnyAsync(s => s.IdUser == user.IdUser);
                    var isTeacher = await db.Teachers.AnyAsync(t => t.IdUser == user.IdUser);

                    if (isTeacher)
                        AuthService.Role = "Teacher";
                    else if (isStudent)
                        AuthService.Role = "Student";
                    else
                        AuthService.Role = "Admin";

                    NavigateToRoleView();
                }
                else
                {
                    ShowError("Неверный email или пароль");
                }
            }
            catch (System.Exception ex)
            {
                ShowError($"Ошибка БД: {ex.Message}");

                if (ex.InnerException != null)
                {
                    ShowError($"Ошибка БД: {ex.Message}\nДетали: {ex.InnerException.Message}");
                }
            }
        }

        private void NavigateToRoleView()
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (AuthService.IsAdmin)
                mainWindow.NavigateTo(new AdminView());
            else if (AuthService.IsTeacher)
                mainWindow.NavigateTo(new TeacherView());
            else if (AuthService.IsStudent)
                mainWindow.NavigateTo(new StudentView());
        }

        private void Register_Click(object sender, MouseButtonEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateTo(new RegisterView());
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}