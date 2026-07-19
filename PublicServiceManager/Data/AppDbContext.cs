using Microsoft.EntityFrameworkCore;
using PublicServiceManager.Models;

namespace PublicServiceManager.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<UserPermission> UserPermissions => Set<UserPermission>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=localhost\\SQLEXPRESS;Database=PublicServiceManager;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserPermission>()
                .HasKey(x => new { x.UserId, x.PermissionId });

            modelBuilder.Entity<User>()
                .HasOne(x => x.Role)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserPermission>()
                .HasOne(x => x.User)
                .WithMany(x => x.UserPermissions)
                .HasForeignKey(x => x.UserId);

            modelBuilder.Entity<UserPermission>()
                .HasOne(x => x.Permission)
                .WithMany(x => x.UserPermissions)
                .HasForeignKey(x => x.PermissionId);

            modelBuilder.Entity<Role>().HasData(

                new Role
                {
                    Id = 1,
                    Name = "Admin",
                    Description = "System Administrator"
                },

                new Role
                {
                    Id = 2,
                    Name = "User",
                    Description = "Normal User"
                });

            modelBuilder.Entity<Permission>().HasData(

                new Permission
                {
                    Id = 1,
                    Name = "ManageUsers",
                    Description = "إدارة المستخدمين"
                },

                new Permission
                {
                    Id = 2,
                    Name = "ManageDepartments",
                    Description = "إدارة الإدارات"
                },

                new Permission
                {
                    Id = 3,
                    Name = "ManageOrganizations",
                    Description = "إدارة الجهات"
                },

                new Permission
                {
                    Id = 4,
                    Name = "IncomingLetters",
                    Description = "الوارد"
                },

                new Permission
                {
                    Id = 5,
                    Name = "OutgoingLetters",
                    Description = "الصادر"
                },

                new Permission
                {
                    Id = 6,
                    Name = "Reports",
                    Description = "التقارير"
                },

                new Permission
                {
                    Id = 7,
                    Name = "Settings",
                    Description = "الإعدادات"
                });
        }
    }
}