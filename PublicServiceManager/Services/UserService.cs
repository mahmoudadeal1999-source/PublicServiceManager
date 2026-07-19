using Microsoft.EntityFrameworkCore;
using PublicServiceManager.Data;
using PublicServiceManager.Models;

namespace PublicServiceManager.Services
{
    public class UserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db)
        {
            _db = db;
        }

        public List<User> GetAllUsers()
        {
            return _db.Users
                .Include(u => u.Role)
                .OrderBy(u => u.FullName)
                .ToList();
        }

        public User? GetById(int id)
        {
            return _db.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Id == id);
        }

        public bool UserNameExists(string userName)
        {
            return _db.Users.Any(x => x.UserName == userName);
        }

        public void Add(User user)
        {
            _db.Users.Add(user);
            _db.SaveChanges();
        }

        public void Update(User user)
        {
            _db.Users.Update(user);
            _db.SaveChanges();
        }

        public void Delete(User user)
        {
            _db.Users.Remove(user);
            _db.SaveChanges();
        }
    }
}