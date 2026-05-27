using Microsoft.EntityFrameworkCore;
using OnlineCoursesApp.Models;
using OnlineCoursesApp.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using OnlineCoursesApp.Views;

namespace OnlineCoursesApp.Views
{
    public partial class RegisterView : Page
    {
        private OnlineCoursesContext dbContext;

        public RegisterView()
        {
            InitializeComponent();
            dbContext = new OnlineCoursesContext();
            LoadLogo();
        }

        private void NameBox_GotFocus(object sender, RoutedEventArgs e)
            => NamePlaceholder.Visibility = Visibility.Collapsed;

        private void NameBox_LostFocus(object sender, RoutedEventArgs e)
            => NamePlaceholder.Visibility = string.IsNullOrEmpty(NameBox.Text)
                ? Visibility.Visible : Visibility.Collapsed;

        private void NameBox_TextChanged(object sender, TextChangedEventArgs e)
            => NamePlaceholder.Visibility = string.IsNullOrEmpty(NameBox.Text)
                ? Visibility.Visible : Visibility.Collapsed;

        private void SurnameBox_GotFocus(object sender, RoutedEventArgs e)
            => SurnamePlaceholder.Visibility = Visibility.Collapsed;

        private void SurnameBox_LostFocus(object sender, RoutedEventArgs e)
            => SurnamePlaceholder.Visibility = string.IsNullOrEmpty(SurnameBox.Text)
                ? Visibility.Visible : Visibility.Collapsed;

        private void SurnameBox_TextChanged(object sender, TextChangedEventArgs e)
            => SurnamePlaceholder.Visibility = string.IsNullOrEmpty(SurnameBox.Text)
                ? Visibility.Visible : Visibility.Collapsed;

        private void EmailBox_GotFocus(object sender, RoutedEventArgs e)
            => EmailPlaceholder.Visibility = Visibility.Collapsed;

        private void EmailBox_LostFocus(object sender, RoutedEventArgs e)
            => EmailPlaceholder.Visibility = string.IsNullOrEmpty(EmailBox.Text)
                ? Visibility.Visible : Visibility.Collapsed;

        private void EmailBox_TextChanged(object sender, TextChangedEventArgs e)
            => EmailPlaceholder.Visibility = string.IsNullOrEmpty(EmailBox.Text)
                ? Visibility.Visible : Visibility.Collapsed;

        private void PasswordBox_GotFocus(object sender, RoutedEventArgs e)
            => PasswordPlaceholder.Visibility = Visibility.Collapsed;

        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e)
            => PasswordPlaceholder.Visibility = string.IsNullOrEmpty(PasswordBox.Password)
                ? Visibility.Visible : Visibility.Collapsed;

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
            => PasswordPlaceholder.Visibility = string.IsNullOrEmpty(PasswordBox.Password)
                ? Visibility.Visible : Visibility.Collapsed;

        private void ConfirmPasswordBox_GotFocus(object sender, RoutedEventArgs e)
            => ConfirmPasswordPlaceholder.Visibility = Visibility.Collapsed;

        private void ConfirmPasswordBox_LostFocus(object sender, RoutedEventArgs e)
            => ConfirmPasswordPlaceholder.Visibility = string.IsNullOrEmpty(ConfirmPasswordBox.Password)
                ? Visibility.Visible : Visibility.Collapsed;

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
            => ConfirmPasswordPlaceholder.Visibility = string.IsNullOrEmpty(ConfirmPasswordBox.Password)
                ? Visibility.Visible : Visibility.Collapsed;

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string surname = SurnameBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Заполните все поля");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                ShowError("Введите корректный email");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("Пароли не совпадают");
                return;
            }

            var passwordPattern = new System.Text.RegularExpressions.Regex("^(?=.*[A-Z])(?=.*\\d)(?=.*[!@#$%^]).{6,}$");
            if (!passwordPattern.IsMatch(password))
            {
                ShowError("Пароль должен содержать минимум 6 символов, одну заглавную букву, одну цифру и один специальный символ (!@#$%^) ");
                return;
            }

            try
            {
                var existingUser = await dbContext.Users
                    .FirstOrDefaultAsync(u => u.EmailAdress == email);

                if (existingUser != null)
                {
                    ShowError("Пользователь с таким email уже существует");
                    return;
                }

                var user = new User
                {
                    Name = name,
                    Surname = surname,
                    EmailAdress = email,
                    Password = password
                };

                dbContext.Users.Add(user);
                await dbContext.SaveChangesAsync();

                var student = new Student { IdUser = user.IdUser };
                dbContext.Students.Add(student);
                await dbContext.SaveChangesAsync();

                MessageBox.Show("Регистрация успешно завершена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                var mainWindow = (MainWindow)Application.Current.MainWindow;
                mainWindow.NavigateTo(new LoginView());
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при регистрации: {ex.Message}");
            }
        }

        private void Login_Click(object sender, MouseButtonEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateTo(new LoginView());
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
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
    }
}
