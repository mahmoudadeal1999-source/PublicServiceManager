using Microsoft.EntityFrameworkCore;
using PublicServiceManager.Data;
using PublicServiceManager.Models;
using PublicServiceManager.ViewModels;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PublicServiceManager.Views.Users
{
    public partial class UsersView : UserControl
    {
        private readonly UserManagementViewModel _viewModel;

        public UsersView()
        {
            InitializeComponent();

            _viewModel = new UserManagementViewModel();
            DataContext = _viewModel;
        }

        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            AddUserWindow window = new AddUserWindow();

            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true)
            {
                _viewModel.LoadUsers();
            }
        }

        private void btnEditUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem == null)
            {
                MessageBox.Show(
                    "اختر مستخدمًا أولاً.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            User user = (User)dgUsers.SelectedItem;

            EditUserWindow window = new EditUserWindow(user);

            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true)
            {
                _viewModel.LoadUsers();
            }
        }

        private void btnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem == null)
            {
                MessageBox.Show(
                    "اختر مستخدمًا أولاً.",
                    "تنبيه",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            User user = (User)dgUsers.SelectedItem;

            if (MessageBox.Show(
                $"هل تريد حذف المستخدم ({user.UserName}) ؟",
                "تأكيد الحذف",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            using var db = new AppDbContext();

            var dbUser = db.Users.First(x => x.Id == user.Id);

            db.Users.Remove(dbUser);

            db.SaveChanges();

            _viewModel.LoadUsers();

            MessageBox.Show(
                "تم حذف المستخدم بنجاح.",
                "نجاح",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _viewModel.SearchUsers(txtSearch.Text);
        }
    }
}