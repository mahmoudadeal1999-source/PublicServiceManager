using System.Windows;
using PublicServiceManager.Data;
using PublicServiceManager.Services;

namespace PublicServiceManager.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthenticationService _authService;

        // Constructor الافتراضي الذي يستخدمه WPF
        public LoginWindow() : this(new AppDbContext())
        {
        }

        // Constructor يستخدم عند تمرير DbContext
        public LoginWindow(AppDbContext db)
        {
            InitializeComponent();

            _authService = new AuthenticationService(db);
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = _authService.Login(
                txtUserName.Text.Trim(),
                txtPassword.Password);

            if (user == null)
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة",
                    "تسجيل الدخول",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            MainDashboard dashboard = new MainDashboard();
            dashboard.Show();

            Close();
        }
    }
}