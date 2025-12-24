using EnterpriseTicketSystem.Domain.Entities;
using EnterpriseTicketSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
//using EnterpriseTicketSystem.Infrastructure.Persistence;


namespace EnterpriseTicketSystem.Infrastructure.Persistence
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            //context.Database.Migrate();
            context.Database.EnsureCreated();
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User
                    {
                        FullName = "Admin User",
                        Email = "admin@example.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                        Role = Role.Admin
                    },
                    new User
                    {
                        FullName = "Manager User",
                        Email = "manager@example.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager123!"),
                        Role = Role.Manager
                    },
                    new User
                    {
                        FullName = "Employee User",
                        Email = "employee@example.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee123!"),
                        Role = Role.Employee
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
