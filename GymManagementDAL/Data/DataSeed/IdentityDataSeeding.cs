using GymManagementDAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Data.DataSeed
{
    public static class IdentityDataSeeding
    {
        public static bool SeedData(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {

            if (!roleManager.Roles.Any())
            {
                var roles = new List<IdentityRole>()
                {
                   new IdentityRole() {Name = "SuperAdmin"},
                   new IdentityRole() {Name = "Admin"}
                };

                foreach (var role in roles)
                {
                    if (!roleManager.RoleExistsAsync(role.Name).Result)
                    {
                        roleManager.CreateAsync(role).Wait();
                    }
                }
            }
            try
            {
                if (!userManager.Users.Any())
                {

                    var superadmin = new ApplicationUser
                    {
                        FirstName = "Mohamed",
                        LastName = "Goda",
                        UserName = "MohamedGoda",
                        Email = "Mohamed@gmail.com",
                        PhoneNumber = "1234567890"
                    };

                    userManager.CreateAsync(superadmin, "P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(superadmin, "SuperAdmin").Wait();

                    var admin = new ApplicationUser
                    {
                        FirstName = "Ahmed",
                        LastName = "Ali",
                        UserName = "AhmedAli",
                        Email = "Ahmed@gmail.com",
                        PhoneNumber = "1234567444"
                    };

                    userManager.CreateAsync(admin, "P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(admin, "Admin").Wait();

                }

                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"seeding Failed: {ex}");
                return false;

            }
        }
    }
}
