using System.Windows;
using PublicServiceManager.Data;
using PublicServiceManager.Services;
using PublicServiceManager.Views;

namespace PublicServiceManager
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var db = new AppDbContext();

            var auth = new AuthenticationService(db);

            auth.Initialize();

            var login = new LoginWindow(db);

            login.Show();
        }
    }
}