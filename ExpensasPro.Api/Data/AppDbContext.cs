using ExpensasPro.Api.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Data;

public class AppDbContext : IdentityDbContext<Usuario, Rol, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ArchivoPublicacion> ArchivosPublicacion => Set<ArchivoPublicacion>();
    public DbSet<Ciudad> Ciudades => Set<Ciudad>();
    public DbSet<CondicionIva> CondicionesIva => Set<CondicionIva>();
    public DbSet<Consorcio> Consorcios => Set<Consorcio>();
    public DbSet<Contrato> Contratos => Set<Contrato>();
    public DbSet<Expensa> Expensas => Set<Expensa>();
    public DbSet<Gestion> Gestiones => Set<Gestion>();
    public DbSet<HistorialCambiosContrato> HistorialCambiosContratos => Set<HistorialCambiosContrato>();
    public DbSet<HistorialCambiosGestion> HistorialCambiosGestiones => Set<HistorialCambiosGestion>();
    public DbSet<HistorialCambiosPedido> HistorialCambiosPedidos => Set<HistorialCambiosPedido>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<Provincia> Provincias => Set<Provincia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Obligatorio para configurar las tablas de ASP.NET Core Identity
        base.OnModelCreating(modelBuilder);
        
        // (Opcional) Renombrar tablas de Identity para que sigan el estilo de tu esquema
        modelBuilder.Entity<Usuario>().ToTable("Usuarios");
        modelBuilder.Entity<Rol>().ToTable("Roles");

        modelBuilder.Entity<ArchivoPublicacion>(entity =>
        {
            entity.Property(e => e.Nombre).HasMaxLength(50);
            
            entity.HasOne(h => h.Usuario)
                .WithMany()
                .HasForeignKey(h => h.UsuarioAdministrativoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        modelBuilder.Entity<Ciudad>(entity =>
        {
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.CodigoPostal).HasMaxLength(50);
            
            entity.HasOne(c => c.Provincia)
                .WithMany(p => p.Ciudades)
                .HasForeignKey(c => c.ProvinciaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        modelBuilder.Entity<CondicionIva>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(50);
        });
        
        modelBuilder.Entity<Consorcio>(entity =>
        {
            entity.Property(e => e.Denominacion).HasMaxLength(300);
            entity.Property(e => e.Domicilio).HasMaxLength(200);
            entity.Property(e => e.Cuit).HasMaxLength(11);
            entity.Property(e => e.Cbu).HasMaxLength(22);
            entity.Property(e => e.CbuCuit).HasMaxLength(11);
            
            entity.HasOne(c => c.Pedido)
                .WithMany(p => p.Consorcios)
                .HasForeignKey(c => c.PedidoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Ciudad)
                .WithMany()
                .HasForeignKey(c => c.CiudadId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.CondicionIva)
                .WithMany()
                .HasForeignKey(c => c.CondicionIvaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Contrato>(entity =>
        {
            entity.Property(e => e.Codigo).HasMaxLength(4).IsRequired();
            entity.Property(e => e.Denominacion).HasMaxLength(300);
            entity.Property(e => e.Domicilio).HasMaxLength(200);
            entity.Property(e => e.Telefono).HasMaxLength(20);
            entity.Property(e => e.EmailPrincipal).HasMaxLength(200);
            entity.Property(e => e.PersonaContacto).HasMaxLength(50);
            entity.Property(e => e.EmailAdministrador).HasMaxLength(200);
            entity.Property(e => e.Cuit).HasMaxLength(11);
            entity.Property(e => e.Cbu).HasMaxLength(22);
            entity.Property(e => e.DomicilioPuntoPago).HasMaxLength(200);
            
            entity.HasOne(c => c.Ciudad)
                .WithMany()
                .HasForeignKey(c => c.CiudadId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.CondicionIva)
                .WithMany()
                .HasForeignKey(c => c.CondicionIvaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.UsuarioRepresentante)
                .WithOne()
                .HasForeignKey<Contrato>(c => c.UsuarioRepresentanteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Expensa>(entity =>
        {
            entity.Property(e => e.Periodo).HasMaxLength(50);
            entity.Property(e => e.NombreUsuarioFinal).HasMaxLength(400);
            entity.Property(e => e.EmailUsuarioFinal).HasMaxLength(80);
            entity.Property(e => e.Ubicacion).HasMaxLength(400);
            entity.Property(e => e.ImportePrimerVencimiento).HasPrecision(10, 2);
            entity.Property(e => e.ImporteSegundoVencimiento).HasPrecision(10, 2);
            entity.Property(e => e.CodigoPago).HasMaxLength(16);
            
            entity.HasOne(e => e.ArchivoPublicacion)
                .WithMany(a => a.Expensas)
                .HasForeignKey(e => e.ArchivoPublicacionId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<Gestion>(entity =>
        {
            entity.HasOne(x => x.Contrato)
                .WithMany()
                .HasForeignKey(x => x.ContratoId)
                .IsRequired();
            
            entity.HasOne(x => x.Usuario)
                .WithMany()
                .HasForeignKey(x => x.UsuarioReponsableId)
                .IsRequired();
        });
        
        modelBuilder.Entity<HistorialCambiosContrato>(entity =>
        {
            entity.Property(e => e.Seccion).HasMaxLength(50);
            entity.Property(e => e.Campo).HasMaxLength(50);
            entity.Property(e => e.ValorPrevio).HasMaxLength(500);
            
            entity.HasOne(h => h.Contrato)
                .WithMany(c => c.HistorialCambios)
                .HasForeignKey(h => h.ContratoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.Usuario)
                .WithMany()
                .HasForeignKey(h => h.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        modelBuilder.Entity<HistorialCambiosGestion>(entity =>
        {
            entity.HasOne(h => h.Gestion)
                .WithMany(g => g.HistorialCambios)
                .HasForeignKey(h => h.GestionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.Usuario)
                .WithMany()
                .HasForeignKey(h => h.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        modelBuilder.Entity<HistorialCambiosPedido>(entity =>
        {
            entity.Property(e => e.PropiedadCambio).HasMaxLength(50);
            entity.Property(e => e.ValorPrevio).HasMaxLength(500);
            
            entity.HasOne(h => h.Pedido)
                .WithMany(p => p.HistorialCambios)
                .HasForeignKey(h => h.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.Usuario)
                .WithMany()
                .HasForeignKey(h => h.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasOne(d => d.Contrato)
                .WithMany()
                .HasForeignKey(d => d.ContratoId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<Provincia>(entity =>
        {
            entity.Property(e => e.Nombre).HasMaxLength(200);
        });
    }
}