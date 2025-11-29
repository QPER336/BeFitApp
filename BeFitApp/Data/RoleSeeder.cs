using Microsoft.AspNetCore.Identity;

namespace BeFitApp.Data
{
    public static class RoleSeeder
    {
        // Tworzenie ról
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
        }
    }
}