using ExpensasPro.Api.Entities;
using Microsoft.AspNetCore.Identity;

namespace ExpensasPro.Api.Data;

public class DbInitializer
{
    public static async Task SeedIdentityAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Rol>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();

        var roles = new[]
        {
            new Rol { Name = "Admin", Descripcion = "Acceso completo al sistema, con permisos para visualizar y realizar todas las operaciones disponibles en cada sección." },
            new Rol { Name = "Representante", Descripcion = "Acceso a las secciones de contratos, pedidos y consorcios, con permisos para gestionar sus registros, excepto la carga y visualización de expensas." },
            new Rol { Name = "Administrativo", Descripcion = "Acceso de solo lectura a las secciones del sistema, con permisos específicos para cargar expensas y visualizar las expensas registradas." }
        };

        foreach (var rol in roles)
        {
            if (!await roleManager.RoleExistsAsync(rol.Name!))
            {
                await roleManager.CreateAsync(rol);
            }
        }

        const string adminEmail = "admin@expensaspro.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser is null)
        {
            adminUser = new Usuario
            {
                UserName = adminEmail,
                Email = adminEmail,
                Nombre = "Administrador",
                Apellido = "Sistema",
                Activo = true,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin1234");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}