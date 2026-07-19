using System;
using System.Windows;
using System.Windows.Threading;
using PublicServiceManager.Data;
using PublicServiceManager.Views.Users;

namespace PublicServiceManager.Views
{
    public partial class MainDashboard : Window
    {
        private readonly DispatcherTimer _timer;

        public MainDashboard()
        {
            InitializeComponent();

            ShowHome();

            txtCurrentUser.Text = "Administrator";
            txtStatus.Text = "جاهز";

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            Timer_Tick(null, null);
        }

        private void Timer_Tick(object? sender, EventArgs? e)
        {
            txtDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void ShowHome()
        {
            MainContent.Content = new HomeView();
            txtStatus.Text = "الصفحة الرئيسية";
        }

        private void ShowUsers()
        {
            try
            {
                MainContent.Content = new UsersView();
                txtStatus.Text = "إدارة المستخدمين";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "UsersView Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            ShowHome();
        }

        private void btnUsers_Click(object sender, RoutedEventArgs e)
        {
            ShowUsers();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "هل تريد تسجيل الخروج؟",
                "تأكيد",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _timer.Stop();

                var login = new LoginWindow(new AppDbContext());
                login.Show();

                Close();
            }
        }
    }
}