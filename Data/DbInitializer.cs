using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PlataformaCreditos.Data;
using PlataformaCreditos.Models;
using System.Security.Claims;

namespace PlataformaCreditos.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // Crear rol Analista si no existe
        if (!await roleManager.RoleExistsAsync("Analista"))
        {
            await roleManager.CreateAsync(new IdentityRole("Analista"));
        }

        // Asegurar que la base de datos existe y aplicar migraciones
        context.Database.EnsureCreated();

        // Verificar si ya hay datos
        if (await context.SolicitudesCredito.AnyAsync())
        {
            return; // Ya inicializado
        }

        // Crear usuario Analista
        var analistaEmail = "analista@plataforma.com";
        var analistaUser = new IdentityUser
        {
            UserName = analistaEmail,
            Email = analistaEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(analistaUser, "Analista123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(analistaUser, "Analista");
            await userManager.AddClaimAsync(analistaUser, new Claim(ClaimTypes.NameIdentifier, analistaUser.Id));
        }

        // Crear usuario cliente
        var clienteEmail = "cliente@plataforma.com";
        var clienteUser = new IdentityUser
        {
            UserName = clienteEmail,
            Email = clienteEmail,
            EmailConfirmed = true
        };

        await userManager.CreateAsync(clienteUser, "Cliente123!");

        // Crear clientes
        var cliente1 = new Cliente
        {
            UsuarioId = clienteUser.Id,
            IngresosMensuales = 5000m,
            Activo = true
        };

        var cliente2 = new Cliente
        {
            UsuarioId = analistaUser.Id,
            IngresosMensuales = 8000m,
            Activo = true
        };

        context.Clientes.AddRange(cliente1, cliente2);
        await context.SaveChangesAsync();

        // Crear solicitudes
        var solicitud1 = new SolicitudCredito
        {
            ClienteId = cliente1.Id,
            MontoSolicitado = 15000m,
            FechaSolicitud = DateTime.Now.AddDays(-5),
            Estado = EstadoSolicitud.Pendiente
        };

        var solicitud2 = new SolicitudCredito
        {
            ClienteId = cliente2.Id,
            MontoSolicitado = 20000m,
            FechaSolicitud = DateTime.Now.AddDays(-10),
            Estado = EstadoSolicitud.Aprobado
        };

        context.SolicitudesCredito.AddRange(solicitud1, solicitud2);
        await context.SaveChangesAsync();
    }
}