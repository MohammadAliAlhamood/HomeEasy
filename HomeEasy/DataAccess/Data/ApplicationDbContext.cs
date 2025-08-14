// ApplicationDbContext.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HomeEasy.Models;
using HomeEasy.Utility;

namespace HomeEasy.DataAcess.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // إعداد العلاقات وتحديد سلوك الحذف
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Service)
                .WithMany()
                .HasForeignKey(b => b.ServiceId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany()
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Service)
                .WithMany()
                .HasForeignKey(r => r.ServiceId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // إضافة بيانات أولية للفئات
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Home Cleaning" },
                new Category { Id = 2, Name = "Plumbing" },
                new Category { Id = 3, Name = "Electrical" }
            );

            // إضافة مستخدمين
            modelBuilder.Entity<ApplicationUser>().HasData(
                // مستخدم مزود خدمة
                new ApplicationUser
                {
                    Id = "1",
                    UserName = "provider@example.com",
                    Email = "provider@example.com",
                    Name = "Service Provider",
                    Role = "ServiceProvider",
                    NormalizedUserName = "PROVIDER@EXAMPLE.COM",
                    NormalizedEmail = "PROVIDER@EXAMPLE.COM",
                    EmailConfirmed = true,
                    PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(null, "Provider@123")
                },
                // مستخدم عميل
                new ApplicationUser
                {
                    Id = "2",
                    UserName = "customer@example.com",
                    Email = "customer@example.com",
                    Name = "Regular Customer",
                    Role = "Customer",
                    NormalizedUserName = "CUSTOMER@EXAMPLE.COM",
                    NormalizedEmail = "CUSTOMER@EXAMPLE.COM",
                    EmailConfirmed = true,
                    PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(null, "Customer@123")
                },
                // 5 موظفين
                new ApplicationUser
                {
                    Id = "3",
                    UserName = "employee1@example.com",
                    Email = "employee1@example.com",
                    Name = "Employee One",
                    Role = SD.Role_Employee,
                    NormalizedUserName = "EMPLOYEE1@EXAMPLE.COM",
                    NormalizedEmail = "EMPLOYEE1@EXAMPLE.COM",
                    EmailConfirmed = true,
                    PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(null, "Employee@123")
                },
                new ApplicationUser
                {
                    Id = "4",
                    UserName = "employee2@example.com",
                    Email = "employee2@example.com",
                    Name = "Employee Two",
                    Role = SD.Role_Employee,
                    NormalizedUserName = "EMPLOYEE2@EXAMPLE.COM",
                    NormalizedEmail = "EMPLOYEE2@EXAMPLE.COM",
                    EmailConfirmed = true,
                    PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(null, "Employee@123")
                },
                new ApplicationUser
                {
                    Id = "5",
                    UserName = "employee3@example.com",
                    Email = "employee3@example.com",
                    Name = "Employee Three",
                    Role = SD.Role_Employee,
                    NormalizedUserName = "EMPLOYEE3@EXAMPLE.COM",
                    NormalizedEmail = "EMPLOYEE3@EXAMPLE.COM",
                    EmailConfirmed = true,
                    PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(null, "Employee@123")
                },
                new ApplicationUser
                {
                    Id = "6",
                    UserName = "employee4@example.com",
                    Email = "employee4@example.com",
                    Name = "Employee Four",
                    Role = SD.Role_Employee,
                    NormalizedUserName = "EMPLOYEE4@EXAMPLE.COM",
                    NormalizedEmail = "EMPLOYEE4@EXAMPLE.COM",
                    EmailConfirmed = true,
                    PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(null, "Employee@123")
                },
                new ApplicationUser
                {
                    Id = "7",
                    UserName = "employee5@example.com",
                    Email = "employee5@example.com",
                    Name = "Employee Five",
                    Role = SD.Role_Employee,
                    NormalizedUserName = "EMPLOYEE5@EXAMPLE.COM",
                    NormalizedEmail = "EMPLOYEE5@EXAMPLE.COM",
                    EmailConfirmed = true,
                    PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(null, "Employee@123")
                }
            );

            // إضافة خدمات لكل موظف
            int serviceId = 3; // بدء ترقيم الخدمات بعد الخدمات الحالية
            for (int employeeId = 3; employeeId <= 7; employeeId++)
            {
                for (int i = 1; i <= 8; i++)
                {
                    modelBuilder.Entity<Service>().HasData(
                        new Service
                        {
                            Id = serviceId,
                            Title = $"Service {i} by Employee {employeeId - 2}",
                            Description = $"Description for Service {i} by Employee {employeeId - 2}",
                            Price = 50 + i * 10,
                            CategoryId = (i % 3) + 1, // يتم التناوب بين الفئات الثلاث
                            ProviderId = employeeId.ToString(),
                            IsAvailable = true
                        }
                    );
                    serviceId++;
                }
            }
        }
    }
}

 