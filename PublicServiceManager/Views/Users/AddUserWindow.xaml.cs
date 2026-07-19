using System;
using System.Linq;
using System.Windows;
using PublicServiceManager.Data;
using PublicServiceManager.Models;
using PublicServiceManager.Services;

namespace PublicServiceManager.Views.Users
{
    public partial class AddUserWindow : Window
    {
        private readonly AppDbContext _db;

        public AddUserWindow()
        {
            InitializeComponent();

            _db = new AppDbContext();

            LoadRoles();
        }

        private void LoadRoles()
        {
            var roles = _db.Roles
                           .OrderBy(r => r.Name)
                           .ToList();

            cmbRoles.ItemsSource = roles;

            if (roles.Any())
                cmbRoles.SelectedIndex = 0;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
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

            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("أدخل كلمة المرور.");
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Password != txtConfirmPassword.Password)
            {
                MessageBox.Show("كلمتا المرور غير متطابقتين.");
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            if (cmbRoles.SelectedItem == null)
            {
                MessageBox.Show("اختر الدور.");
                return;
            }

            string userName = txtUserName.Text.Trim();

            if (_db.Users.Any(u => u.UserName == userName))
            {
                MessageBox.Show("اسم المستخدم موجود بالفعل.");
                return;
            }

            // تشفير كلمة المرور
            var passwordData = PasswordService.HashPassword(txtPassword.Password);

            var selectedRole = (Role)cmbRoles.SelectedItem;

            User user = new User
            {
                UserName = userName,
                FullName = txtFullName.Text.Trim(),
                PasswordHash = passwordData.Hash,
                PasswordSalt = passwordData.Salt,
                RoleId = selectedRole.Id,
                IsActive = chkIsActive.IsChecked == true,
                CreatedAt = DateTime.Now
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            MessageBox.Show(
                "تم إضافة المستخدم بنجاح.",
                "نجاح",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }
    }
}