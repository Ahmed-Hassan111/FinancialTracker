using Microsoft.AspNetCore.Identity;
using FinancialTracker.Models;

namespace FinancialTracker.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            // Create admin user
            var adminEmail = "admin@financialtracker.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true,
                    CurrentBalance = 10000.00m
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create sample users
            var sampleUsers = new[]
            {
                new { Email = "user1@gmail.com", FullName = "User1", Balance = 5000.00m },
                new { Email = "user2@gmail.com", FullName = "User2", Balance = 7500.00m },
                new { Email = "user3@gmail.com", FullName = "User", Balance = 3000.00m }
            };

            foreach (var userInfo in sampleUsers)
            {
                var user = await userManager.FindByEmailAsync(userInfo.Email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = userInfo.Email,
                        Email = userInfo.Email,
                        FullName = userInfo.FullName,
                        EmailConfirmed = true,
                        CurrentBalance = userInfo.Balance
                    };

                    var result = await userManager.CreateAsync(user, "User123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "User");
                    }
                }
            }

            // Create sample projects
            if (!context.Projects.Any())
            {
                var projects = new[]
                {
                    new Project { Name = "Real Estate Investment", TotalCapital = 500000.00m },
                    new Project { Name = "Tech Startup Fund", TotalCapital = 250000.00m },
                    new Project { Name = "Crypto Trading Pool", TotalCapital = 100000.00m }
                };

                context.Projects.AddRange(projects);
                await context.SaveChangesAsync();

                // Add participations
                var users = await userManager.GetUsersInRoleAsync("User");
                var projectList = context.Projects.ToList();

                if (users.Any() && projectList.Any())
                {
                    var participations = new List<Participation>
                    {
                        new Participation { UserId = users[0].Id, ProjectId = projectList[0].Id, PercentageShare = 25.0m },
                        new Participation { UserId = users[1].Id, ProjectId = projectList[0].Id, PercentageShare = 30.0m },
                        new Participation { UserId = users[2].Id, ProjectId = projectList[0].Id, PercentageShare = 20.0m },
                        new Participation { UserId = users[0].Id, ProjectId = projectList[1].Id, PercentageShare = 40.0m },
                        new Participation { UserId = users[1].Id, ProjectId = projectList[1].Id, PercentageShare = 35.0m },
                        new Participation { UserId = users[0].Id, ProjectId = projectList[2].Id, PercentageShare = 50.0m },
                        new Participation { UserId = users[2].Id, ProjectId = projectList[2].Id, PercentageShare = 30.0m }
                    };

                    context.Participations.AddRange(participations);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
} 