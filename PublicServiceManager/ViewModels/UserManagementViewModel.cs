using Microsoft.EntityFrameworkCore;
using PublicServiceManager.Data;
using PublicServiceManager.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace PublicServiceManager.ViewModels
{
    public class UserManagementViewModel : BaseViewModel
    {
        private readonly AppDbContext _db;

        public ObservableCollection<User> Users { get; } = new();

        public UserManagementViewModel()
        {
            _db = new AppDbContext();
            LoadUsers();
        }

        public void LoadUsers()
        {
            _db.ChangeTracker.Clear();

            Users.Clear();

            var users = _db.Users
                           .Include(u => u.Role)
                           .OrderBy(u => u.UserName)
                           .ToList();

            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        public void SearchUsers(string keyword)
        {
            _db.ChangeTracker.Clear();

            Users.Clear();

            keyword = keyword?.Trim() ?? "";

            var users = _db.Users
                           .Include(u => u.Role)
                           .Where(u =>
                               u.UserName.Contains(keyword) ||
                               u.FullName.Contains(keyword))
                           .OrderBy(u => u.UserName)
                           .ToList();

            foreach (var user in users)
            {
                Users.Add(user);
            }
        }
    }
}