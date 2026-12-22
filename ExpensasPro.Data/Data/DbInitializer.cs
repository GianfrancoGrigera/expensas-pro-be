using ExpensasPro.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExpensasPro.Data.Data;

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
    
    public static async Task SeedInitialDataAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // 1. Condiciones frente al IVA
        if (!await context.CondicionesIva.AnyAsync())
        {
            var condicionesIva = new List<CondicionIva>
            {
                new() { Descripcion = "Responsable Inscripto" },
                new() { Descripcion = "Monotributista" },
                new() { Descripcion = "Exento" },
                new() { Descripcion = "Consumidor Final" },
            };

            await context.CondicionesIva.AddRangeAsync(condicionesIva);
            await context.SaveChangesAsync();
        }

        // 2. Provincias y Ciudades iniciales
        if (!await context.Provincias.AnyAsync())
        {
            var provincias = new List<Provincia>
            {
                new()
                {
                    Nombre = "Ciudad Autónoma de Buenos Aires",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Ciudad Autónoma de Buenos Aires", CodigoPostal = "1000" }
                    }
                },
                new()
                {
                    Nombre = "Buenos Aires",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "La Plata", CodigoPostal = "1900" },
                        new() { Nombre = "Mar del Plata", CodigoPostal = "7600" },
                        new() { Nombre = "Bahía Blanca", CodigoPostal = "8000" },
                        new() { Nombre = "San Isidro", CodigoPostal = "1642" },
                        new() { Nombre = "Vicente López", CodigoPostal = "1638" },
                        new() { Nombre = "Quilmes", CodigoPostal = "1878" }
                    }
                },
                new()
                {
                    Nombre = "Santa Fe",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Rosario", CodigoPostal = "2000" },
                        new() { Nombre = "Santa Fe", CodigoPostal = "3000" },
                        new() { Nombre = "Rafaela", CodigoPostal = "2300" },
                        new() { Nombre = "Venado Tuerto", CodigoPostal = "2600" },
                        new() { Nombre = "Reconquista", CodigoPostal = "3560" },
                        new() { Nombre = "Villa Gobernador Gálvez", CodigoPostal = "2124" },
                        new() { Nombre = "San Lorenzo", CodigoPostal = "2200" }
                    }
                },
                new()
                {
                    Nombre = "Córdoba",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Córdoba", CodigoPostal = "5000" },
                        new() { Nombre = "Río Cuarto", CodigoPostal = "5800" },
                        new() { Nombre = "Villa Carlos Paz", CodigoPostal = "5152" },
                        new() { Nombre = "Villa María", CodigoPostal = "5900" }
                    }
                },
                new()
                {
                    Nombre = "Mendoza",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Mendoza", CodigoPostal = "5500" },
                        new() { Nombre = "San Rafael", CodigoPostal = "5600" },
                        new() { Nombre = "Godoy Cruz", CodigoPostal = "5501" }
                    }
                },
                new()
                {
                    Nombre = "Tucumán",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "San Miguel de Tucumán", CodigoPostal = "4000" },
                        new() { Nombre = "Yerba Buena", CodigoPostal = "4107" }
                    }
                },
                new()
                {
                    Nombre = "Entre Ríos",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Paraná", CodigoPostal = "3100" },
                        new() { Nombre = "Concordia", CodigoPostal = "3200" },
                        new() { Nombre = "Gualeguaychú", CodigoPostal = "2820" }
                    }
                },
                new()
                {
                    Nombre = "Salta",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Salta", CodigoPostal = "4400" }
                    }
                },
                new()
                {
                    Nombre = "Misiones",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Posadas", CodigoPostal = "3300" },
                        new() { Nombre = "Puerto Iguazú", CodigoPostal = "3370" }
                    }
                },
                new()
                {
                    Nombre = "Chaco",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Resistencia", CodigoPostal = "3500" }
                    }
                },
                new()
                {
                    Nombre = "Corrientes",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Corrientes", CodigoPostal = "3400" }
                    }
                },
                new()
                {
                    Nombre = "Santiago del Estero",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Santiago del Estero", CodigoPostal = "4200" }
                    }
                },
                new()
                {
                    Nombre = "San Juan",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "San Juan", CodigoPostal = "5400" }
                    }
                },
                new()
                {
                    Nombre = "Jujuy",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "San Salvador de Jujuy", CodigoPostal = "4600" }
                    }
                },
                new()
                {
                    Nombre = "Río Negro",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Viedma", CodigoPostal = "8500" },
                        new() { Nombre = "San Carlos de Bariloche", CodigoPostal = "8400" },
                        new() { Nombre = "General Roca", CodigoPostal = "8332" }
                    }
                },
                new()
                {
                    Nombre = "Neuquén",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Neuquén", CodigoPostal = "8300" },
                        new() { Nombre = "San Martín de los Andes", CodigoPostal = "8370" }
                    }
                },
                new()
                {
                    Nombre = "Formosa",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Formosa", CodigoPostal = "3600" }
                    }
                },
                new()
                {
                    Nombre = "Chubut",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Rawson", CodigoPostal = "9103" },
                        new() { Nombre = "Comodoro Rivadavia", CodigoPostal = "9000" },
                        new() { Nombre = "Puerto Madryn", CodigoPostal = "9120" }
                    }
                },
                new()
                {
                    Nombre = "San Luis",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "San Luis", CodigoPostal = "5700" },
                        new() { Nombre = "Villa Mercedes", CodigoPostal = "5730" }
                    }
                },
                new()
                {
                    Nombre = "Catamarca",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "San Fernando del Valle de Catamarca", CodigoPostal = "4700" }
                    }
                },
                new()
                {
                    Nombre = "La Rioja",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "La Rioja", CodigoPostal = "5300" }
                    }
                },
                new()
                {
                    Nombre = "La Pampa",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Santa Rosa", CodigoPostal = "6300" }
                    }
                },
                new()
                {
                    Nombre = "Santa Cruz",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Río Gallegos", CodigoPostal = "9400" },
                        new() { Nombre = "El Calafate", CodigoPostal = "9405" }
                    }
                },
                new()
                {
                    Nombre = "Tierra del Fuego, Antártida e Islas del Atlántico Sur",
                    Ciudades = new List<Ciudad>
                    {
                        new() { Nombre = "Ushuaia", CodigoPostal = "9410" },
                        new() { Nombre = "Río Grande", CodigoPostal = "9420" }
                    }
                }
            };

            await context.Provincias.AddRangeAsync(provincias);
            await context.SaveChangesAsync();
        }
    }
}