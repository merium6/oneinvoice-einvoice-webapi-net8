using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Identity.Services
{
    public class SeedDataService : ISeedDataService
    {
        public async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            string[] roleNames = { "SuperAdmin" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new ApplicationRole(roleName));
                }
            }
        }

        public async Task SeedSuperAdminUserAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            var superAdminRole = await roleManager.FindByNameAsync("SuperAdmin");

            if (superAdminRole == null)
            {
                superAdminRole = new ApplicationRole("SuperAdmin");
                await roleManager.CreateAsync(superAdminRole);
            }

            var superAdminUser = await userManager.FindByNameAsync("superadmin");

            if (superAdminUser == null)
            {
                superAdminUser = new ApplicationUser
                (
                    "Ahsan Mehmood",
                    "ahsanmehmood454@gmail.com",
                     "superadmin",
                     GenerateSalt(),
                     GenerateCipherHeader()
                );

                var result = await userManager.CreateAsync(superAdminUser, "P@ssw0rd!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                }
            }
        }

        private byte[] GenerateSalt()
        {
            // Implement your logic to generate a salt
            return new byte[16];
        }

        private string GenerateCipherHeader()
        {
            // Implement your logic to generate a cipher header
            return "cipherHeader";
        }
    }
}
