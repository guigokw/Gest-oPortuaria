using GestãoPortuaria.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestãoPortuaria.Security;

public static class InicializacaoIdentity
{
    public static async Task ConfigurarAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<PortoDbContext>();
        foreach (var role in new[] { "Administrador", "Operador", "Consulta" })
        {
            if (!await roles.RoleExistsAsync(role))
                Verificar(await roles.CreateAsync(new IdentityRole(role)));
        }

        var email = configuration["AdministradorInicial:Email"];
        var senha = configuration["AdministradorInicial:Senha"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(senha))
        {
            if ((await users.GetUsersInRoleAsync("Administrador")).Count == 0)
                scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("InicializacaoIdentity")
                    .LogWarning("Nenhum administrador cadastrado. Configure as credenciais iniciais para criar o primeiro administrador.");
            return;
        }
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            throw new InvalidOperationException("Configure o e-mail e a senha do administrador inicial juntos.");
        if ((await users.GetUsersInRoleAsync("Administrador")).Count != 0) return;

        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = await users.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            Verificar(await users.CreateAsync(user, senha));
        }
        else
        {
            if (!await users.CheckPasswordAsync(user, senha))
                throw new InvalidOperationException("A senha do administrador inicial não corresponde à conta existente.");
            foreach (var validator in users.PasswordValidators)
                Verificar(await validator.ValidateAsync(users, user, senha));
            Verificar(await users.UpdateSecurityStampAsync(user));
        }

        Verificar(await users.AddToRoleAsync(user, "Administrador"));
        await transaction.CommitAsync();
    }

    private static void Verificar(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
    }
}
