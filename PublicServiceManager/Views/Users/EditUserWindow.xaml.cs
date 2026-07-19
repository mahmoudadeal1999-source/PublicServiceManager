using System;
using System.Linq;
using System.Windows;
using PublicServiceManager.Data;
using PublicServiceManager.Models;

namespace PublicServiceManager.Views.Users
{
    public partial class EditUserWindow : Window
    {
        private readonly AppDbContext _db;
        private readonly User _user;

        public EditUserWindow(User user)
        {
            InitializeComponent();

            _db = new AppDbContext();

            _user = _db.Users.First(x => x.Id == user.Id);

            LoadRoles();
            LoadUserData();
        }

        private void LoadRoles()
        {
            var roles = _db.Roles
                           .OrderBy(r => r.Name)
                           .ToList();

            cmbRoles.ItemsSource = roles;
        }

        private void LoadUserData()
        {
            txtUserName.Text = _user.UserName;
            txtFullName.Text = _user.FullName;
            chkIsActive.IsChecked = _user.IsActive;

            cmbRoles.SelectedItem = _db.Roles.First(r => r.Id == _user.RoleId);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("أدخل اسم المستخدم.");
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("أدخل الاسم الكامل.");
                txtFullName.Focus();
                return;
            }

            if (_db.Users.Any(x =>
                    x.UserName == txtUserName.Text.Trim() &&
                    x.Id != _user.Id))
            {
                MessageBox.Show("اسم المستخدم موجود بالفعل.");
                return;
            }

            var role = (Role)cmbRoles.SelectedItem;

            _user.UserName = txtUserName.Text.Trim();
            _user.FullName = txtFullName.Text.Trim();
            _user.RoleId = role.Id;
            _user.IsActive = chkIsActive.IsChecked == true;

            _db.SaveChanges();

            MessageBox.Show(
                "تم تعديل المستخدم بنجاح.",
                "نجاح",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}