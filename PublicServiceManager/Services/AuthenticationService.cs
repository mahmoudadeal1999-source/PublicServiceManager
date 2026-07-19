using Microsoft.EntityFrameworkCore;
using PublicServiceManager.Data;
using PublicServiceManager.Models;

namespace PublicServiceManager.Services
{
    public class AuthenticationService
    {
        private readonly AppDbContext _db;

        public static User? CurrentUser { get; private set; }

        public AuthenticationService(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// إنشاء قاعدة البيانات وإنشاء المستخدم الافتراضي أول مرة.
        /// </summary>
        public void Initialize()
        {
            _db.Database.EnsureCreated();

            CreateDefaultAdmin();
        }

        private void CreateDefaultAdmin()
        {
            if (_db.Users.Any())
                return;

            var password = PasswordService.HashPassword("admin123");

            var admin = new User
            {
                UserName = "admin",
                FullName = "System Administrator",
                PasswordHash = password.Hash,
                PasswordSalt = password.Salt,
                RoleId = 1,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _db.Users.Add(admin);
            _db.SaveChanges();
        }

        public User? Login(string userName, string password)
        {
            var user = _db.Users
                .Include(u => u.Role)
                .Include(u => u.UserPermissions)
                .FirstOrDefault(u => u.UserName == userName);

            if (user == null)
                return null;

            if (!user.IsActive)
                return null;

            bool isValid = PasswordService.VerifyPassword(
                password,
                user.PasswordHash,
                user.PasswordSalt);

            if (!isValid)
                return null;

            user.LastLoginAt = DateTime.Now;

            _db.SaveChanges();

            CurrentUser = user;

            return user;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public bool IsLoggedIn()
        {
            return CurrentUser != null;
        }

        public User? GetCurrentUser()
        {
            return CurrentUser;
        }
    }
}