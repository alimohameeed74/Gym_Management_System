using Gym_Management_System.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace Gym_Management_System.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager
            ,UserManager<ApplicationUser> userManager,ILogger logger)
        {

            // Create Roles
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Create Users
            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "Admin@gym.com",
                    PhoneNumber = "01000000000"
                };
                var admin = new ApplicationUser
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "desk@gym.com",
                    PhoneNumber = "01100000000"
                };
                // Assign Roles to Users
                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                }
                result = await userManager.CreateAsync(admin, "P@ssw0rd@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
                logger.LogInformation("Seed Identity User");
            }
        } 
    }
}
