using OnlineCoursesApp.Models;

namespace OnlineCoursesApp.Services
{
    public static class AuthService
    {
        public static User? CurrentUser { get; set; }
        public static string Role { get; set; } = string.Empty;

        public static bool IsAdmin => Role == "Admin";
        public static bool IsTeacher => Role == "Teacher";
        public static bool IsStudent => Role == "Student";

        public static void Logout()
        {
            CurrentUser = null;
            Role = string.Empty;
        }
    }
}
