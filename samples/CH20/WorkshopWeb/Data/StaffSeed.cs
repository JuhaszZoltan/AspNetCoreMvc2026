using Microsoft.AspNetCore.Identity;
using WorkshopWeb.Models;

namespace WorkshopWeb.Data;

// 9.3: jelszó nincs a kódban; User Secretsből vagy környezeti változóból jön.
public static class StaffSeed
{
    // Az első munkatárs a beállításokból; ha nincs megadva, nem csinál semmit.
    public static async Task RunAsync(IServiceProvider services, IConfiguration configuration)
    {
        string? email = configuration["Staff:Email"];
        string? password = configuration["Staff:Password"];
        if (email is null || password is null)
        {
            return;
        }
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        UserManager<AppUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }
        AppUser user = new() { UserName = email, Email = email, FullName = "Korong munkatárs" };
        IdentityResult result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }
        await userManager.AddToRoleAsync(user, RoleNames.Staff);
    }
}
