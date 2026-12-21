using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PortalLDE.Domain.Constants;
using PortalLDE.Domain.Enums;
using PortalLDE.Infrastructure.Data.Entities;

namespace PortalLDE.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUserEntity>>();
        var config = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        foreach (var role in Roles.AllRoles)
        {
            if (await roleManager.RoleExistsAsync(role))
                continue;

            var roleResult = await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            if (!roleResult.Succeeded)
            {
                var roleErrors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                logger.LogError("Falha ao criar a role {Role}: {Erros}", role, roleErrors);
            }
        }

        var email = config["SEED_ADMIN_EMAIL"];
        var password = config["SEED_ADMIN_PASSWORD"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("SEED_ADMIN_EMAIL/SEED_ADMIN_PASSWORD não definidos. Admin não criado.");
            return;
        }

        if (await userManager.FindByEmailAsync(email) is not null)
            return;

        var admin = new ApplicationUserEntity
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Name = config["SEED_ADMIN_NAME"] ?? "Administrador",
            Cpf = config["SEED_ADMIN_CPF"] ?? "00000000000",
            Status = UserStatus.Active
        };

        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            logger.LogError("Falha ao criar o admin: {Erros}", errors);
            return;
        }

        var roleAssign = await userManager.AddToRoleAsync(admin, Roles.Admin);
        if (!roleAssign.Succeeded)
        {
            var errors = string.Join("; ", roleAssign.Errors.Select(e => e.Description));
            logger.LogError("Admin criado, mas falhou ao atribuir a role {Role}: {Erros}", Roles.Admin, errors);
            return;
        }

        logger.LogInformation("Administrador criado: {Email}", email);
    }
}