using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PlataformaCreditos.Models;

namespace PlataformaCreditos.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<SolicitudCredito> SolicitudesCredito { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Restricciones Cliente
        builder.Entity<Cliente>(entity =>
        {
            entity.HasKey(c => c.Id);
            
            entity.Property(c => c.IngresosMensuales)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Restricciones SolicitudCredito
        builder.Entity<SolicitudCredito>(entity =>
        {
            entity.HasKey(s => s.Id);
            
            entity.Property(s => s.MontoSolicitado)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.Property(s => s.FechaSolicitud)
                .IsRequired();

            entity.Property(s => s.Estado)
                .IsRequired();

            entity.HasOne(s => s.Cliente)
                .WithMany(c => c.Solicitudes)
                .HasForeignKey(s => s.ClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Restricción: Un cliente solo puede tener una solicitud Pendiente
            entity.HasIndex(s => new { s.ClienteId, s.Estado })
                .HasFilter("[Estado] = 0")
                .IsUnique();
        });
    }
}
