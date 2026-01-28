using Microsoft.EntityFrameworkCore;
using StoreApp.Domain.Entities;

namespace StoreApp.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.Property(e => e.Codigo)
                  .ValueGeneratedNever(); // El código se genera en la entidad

            entity.Property(e => e.Nombre)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(e => e.Precio)
                  .IsRequired()
                  .HasColumnType("decimal(18,2)");

            entity.Property(e => e.Stock)
                  .IsRequired();

            entity.Property(e => e.Estado)
                  .IsRequired()
                  .HasConversion<string>(); // Guarda el enum como string en la BD

            entity.ToTable("Productos");
        });
    }
}
