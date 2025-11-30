using Domain.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentation.Data;
using Shared.DTOs.Auth;

namespace Presistance.Data.DataSeed.IdentitySeed;
public class SeedRolesAndAdmin
{
    private readonly RoleManager<Role> roleManager;
    private readonly UserManager<User> userManager;
    // Constructor injection
    public SeedRolesAndAdmin(RoleManager<Role> _roleManager, UserManager<User> _userManager)
    {
        roleManager = _roleManager;
        userManager = _userManager;
    }
    public async Task SeedAsync()
    {
        try
        {

            var roles = new[] { UserRoles.Admin, UserRoles.Student, UserRoles.Receptionist, UserRoles.Teacher };
            // -----------------------------------------
            // 1) Seed Roles
            // -----------------------------------------

            foreach (var r in roles)
            {
                if (!await roleManager.RoleExistsAsync(r))
                    await roleManager.CreateAsync(new Role { Name = r });
            }

            // -----------------------------------------
            // 2) Seed Admin User
            // -----------------------------------------
            await CreateUserIfNotExists(userManager,
                email: "admin@school.local",
                first: "Super", last: "Admin",
                role: UserRoles.Admin);

            // -----------------------------------------
            // 3) Seed Teacher
            // -----------------------------------------
            await CreateUserIfNotExists(userManager,
                email: "Teacher@school.local",
                first: "Mohammed", last: "Gamal",
                role: UserRoles.Teacher);

            // -----------------------------------------
            // 4) Seed Student
            // -----------------------------------------
            await CreateUserIfNotExists(userManager,
                email: "Student@school.local",
                first: "Ahmed", last: "Sayed",
                role: UserRoles.Student);


            // -----------------------------------------
            // 5) Reception
            // -----------------------------------------
            await CreateUserIfNotExists(userManager,
                email: "Reception@school.local",
                first: "Mariem", last: "Mohammed",
                role: UserRoles.Receptionist);
        }
        catch (Exception ex)
        {
            throw;
        }

    }

    // Helper method
    private static async Task CreateUserIfNotExists(
        UserManager<User> userManager,
        string email, string first, string last, string role)
    {
        if (await userManager.FindByEmailAsync(email) != null)
            return;

        var user = new User
        {
            UserName = email,
            Email = email,
            FirstName = first,
            LastName = last,
            Role = role,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, "Admin@1234");

        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
    }
}
