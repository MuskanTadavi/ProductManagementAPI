using BCrypt.Net;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Seed Admin
            if (!context.Users.Any(x => x.Role == "Admin"))
            {
                context.Users.Add(new User
                {
                    Name = "Administrator",
                    Email = "admin@gmail.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = "Admin"
                });

                context.SaveChanges();
            }

            // Seed Skills
            if (!context.Skills.Any())
            {
                context.Skills.AddRange(
                    new Skill { SkillName = "ASP.NET Core" },
                    new Skill { SkillName = "Angular" },
                    new Skill { SkillName = "SQL Server" },
                    new Skill { SkillName = "React" },
                    new Skill { SkillName = "Azure" },
                    new Skill { SkillName = "JavaScript" }
                );

                context.SaveChanges();
            }
        }
    }
}