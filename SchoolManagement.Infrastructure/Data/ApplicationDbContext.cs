using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Entities;
using System.Security.Cryptography;

namespace SchoolManagement.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<School> Schools { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // RELATIONSHIPS
            modelBuilder.Entity<School>()
                .HasMany(s => s.Classes)
                .WithOne(c => c.School)
                .HasForeignKey(c => c.SchoolId);

            modelBuilder.Entity<Class>()
                .HasMany(c => c.Students)
                .WithOne(s => s.Class)
                .HasForeignKey(s => s.ClassId);

            modelBuilder.Entity<Class>()
                .HasOne(c => c.TeacherUser)
                .WithMany()
                .HasForeignKey(c => c.TeacherUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Student)
                .WithOne(s => s.User)
                .HasForeignKey<Student>(s => s.UserId);

            // SEED USERS (Teachers and Students)
            var teacher1 = new User { Id = 1, Email = "teacher@test.com", PasswordHash = HashPassword("Password@123"), Role = "Teacher", FirstName = "Ramesh", LastName = "Kumar", IsActive = true };
            var teacher2 = new User { Id = 2, Email = "saritha@test.com", PasswordHash = HashPassword("Password@123"), Role = "Teacher", FirstName = "Saritha", LastName = "Nair", IsActive = true };
            var teacher3 = new User { Id = 3, Email = "manoj@test.com", PasswordHash = HashPassword("Password@123"), Role = "Teacher", FirstName = "Manoj", LastName = "Pillai", IsActive = true };
            var teacher4 = new User { Id = 9, Email = "anita@test.com", PasswordHash = HashPassword("Password@123"), Role = "Teacher", FirstName = "Anita", LastName = "Menon", IsActive = true };
            
            var studentUser1 = new User { Id = 4, Email = "rahul@test.com", PasswordHash = HashPassword("Student@123"), Role = "Student", FirstName = "Rahul", LastName = "Nair", IsActive = true };
            var studentUser2 = new User { Id = 5, Email = "sneha@test.com", PasswordHash = HashPassword("Student@123"), Role = "Student", FirstName = "Sneha", LastName = "V", IsActive = true };
            var studentUser3 = new User { Id = 6, Email = "arjun@test.com", PasswordHash = HashPassword("Student@123"), Role = "Student", FirstName = "Arjun", LastName = "K", IsActive = true };
            var studentUser4 = new User { Id = 7, Email = "meera@test.com", PasswordHash = HashPassword("Student@123"), Role = "Student", FirstName = "Meera", LastName = "S", IsActive = true };
            var studentUser5 = new User { Id = 10, Email = "vijay@test.com", PasswordHash = HashPassword("Student@123"), Role = "Student", FirstName = "Vijay", LastName = "P", IsActive = true };
            var studentUser6 = new User { Id = 11, Email = "priya@test.com", PasswordHash = HashPassword("Student@123"), Role = "Student", FirstName = "Priya", LastName = "R", IsActive = true };
            var studentUser7 = new User { Id = 12, Email = "kiran@test.com", PasswordHash = HashPassword("Student@123"), Role = "Student", FirstName = "Kiran", LastName = "S", IsActive = true };
            var studentUser8 = new User { Id = 13, Email = "divya@test.com", PasswordHash = HashPassword("Student@123"), Role = "Student", FirstName = "Divya", LastName = "M", IsActive = true };
            var studentUser9 = new User { Id = 14, Email = "aditya@test.com", PasswordHash = HashPassword("Student@123"), Role = "Student", FirstName = "Aditya", LastName = "K", IsActive = true };
            var superAdmin = new User { Id = 8, Email = "admin@test.com", PasswordHash = HashPassword("Admin@123"), Role = "SuperAdmin", FirstName = "Super", LastName = "Admin", IsActive = true };

            modelBuilder.Entity<User>().HasData(teacher1, teacher2, teacher3, teacher4, studentUser1, studentUser2, studentUser3, studentUser4, studentUser5, studentUser6, studentUser7, studentUser8, studentUser9, superAdmin);

            // SEED SCHOOLS
            modelBuilder.Entity<School>().HasData(
                new School { Id = 1, SchoolName = "Kerala Model School", Address = "Trivandrum", City = "TVM", State = "Kerala", Postcode = "695001" },
                new School { Id = 2, SchoolName = "St. Marys High School", Address = "Kochi", City = "EKM", State = "Kerala", Postcode = "682001" },
                new School { Id = 3, SchoolName = "Govt. HSS", Address = "Kozhikode", City = "KZD", State = "Kerala", Postcode = "673001" }
            );

            // SEED CLASSES
            modelBuilder.Entity<Class>().HasData(
                new Class { Id = 1, ClassName = "Class 10A", ClassCode = "10A-2026", TeacherUserId = 1, SchoolId = 1 },
                new Class { Id = 2, ClassName = "Class 10B", ClassCode = "10B-2026", TeacherUserId = 2, SchoolId = 1 },
                new Class { Id = 3, ClassName = "Class 9A", ClassCode = "9A-2026", TeacherUserId = 3, SchoolId = 2 },
                new Class { Id = 7, ClassName = "Class 8A", ClassCode = "8A-2026", TeacherUserId = 4, SchoolId = 3 },
                new Class { Id = 8, ClassName = "Class 8B", ClassCode = "8B-2026", TeacherUserId = 1, SchoolId = 1 },
                new Class { Id = 9, ClassName = "Class 9B", ClassCode = "9B-2026", TeacherUserId = 2, SchoolId = 1 }
            );

            // SEED STUDENTS
            modelBuilder.Entity<Student>().HasData(
                // Ramesh's Class 10A students
                new Student { Id = 1, UserId = 4, DateOfBirth = new DateTime(2010, 5, 10), Gender = "Male", ClassId = 1, Points = 10, IsActive = true },
                new Student { Id = 2, UserId = 5, DateOfBirth = new DateTime(2010, 8, 15), Gender = "Female", ClassId = 1, Points = 15, IsActive = true },
                new Student { Id = 9, UserId = 10, DateOfBirth = new DateTime(2010, 3, 20), Gender = "Male", ClassId = 1, Points = 8, IsActive = true },
                
                // Saritha's Class 10B students
                new Student { Id = 3, UserId = 6, DateOfBirth = new DateTime(2010, 1, 20), Gender = "Male", ClassId = 2, Points = 5, IsActive = true },
                new Student { Id = 5, UserId = 11, DateOfBirth = new DateTime(2010, 6, 12), Gender = "Female", ClassId = 2, Points = 12, IsActive = true },
                
                // Manoj's Class 9A students
                new Student { Id = 4, UserId = 7, DateOfBirth = new DateTime(2011, 3, 5), Gender = "Female", ClassId = 3, Points = 20, IsActive = true },
                new Student { Id = 6, UserId = 12, DateOfBirth = new DateTime(2011, 7, 8), Gender = "Male", ClassId = 3, Points = 18, IsActive = true },
                
                // Anita's Class 8A students
                new Student { Id = 10, UserId = 13, DateOfBirth = new DateTime(2012, 2, 14), Gender = "Female", ClassId = 7, Points = 25, IsActive = true },
                
                // Ramesh's Class 8B students
                new Student { Id = 11, UserId = 14, DateOfBirth = new DateTime(2012, 9, 25), Gender = "Male", ClassId = 8, Points = 0, IsActive = true }
            );
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
