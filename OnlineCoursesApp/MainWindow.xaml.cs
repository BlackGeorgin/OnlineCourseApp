using OnlineCoursesApp.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OnlineCoursesApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                try
                {
                    var packUri = new System.Uri("pack://application:,,,/Resources/logo.png", System.UriKind.Absolute);
                    this.Icon = new System.Windows.Media.Imaging.BitmapImage(packUri);
                }
                catch
                {
                    var baseDir = System.AppDomain.CurrentDomain.BaseDirectory;
                    var jpg = System.IO.Path.Combine(baseDir, "Resources", "logo.jpg");
                    var png = System.IO.Path.Combine(baseDir, "Resources", "logo.png");
                    var ico = System.IO.Path.Combine(baseDir, "Resources", "app.ico");
                    string iconPath = null;
                    if (System.IO.File.Exists(jpg)) iconPath = jpg;
                    else if (System.IO.File.Exists(png)) iconPath = png;
                    else if (System.IO.File.Exists(ico)) iconPath = ico;
                    if (!string.IsNullOrEmpty(iconPath))
                    {
                        this.Icon = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(iconPath));
                    }
                }
            }
            catch { }

            MainFrame.Navigate(new LoginView());
        }
        public void NavigateTo(Page page)
        {
            MainFrame.Navigate(page);
        }
    }
}