using System;
using System.Collections.Generic;
using BitSuite.core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BitSuite.core.Data;

public partial class TestContext : DbContext
{
    public TestContext()
    {
    }

    public TestContext(DbContextOptions<TestContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Estado> Estados { get; set; }

    public virtual DbSet<FactorCosto> FactorCostos { get; set; }

    public virtual DbSet<FactorCostoDetalle> FactorCostoDetalles { get; set; }

    public virtual DbSet<LogCargaFactore> LogCargaFactores { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<ProductoCategoriaDetalle> ProductoCategoriaDetalles { get; set; }

    public virtual DbSet<ProductoCategorium> ProductoCategoria { get; set; }

    public virtual DbSet<ProductoEmpresa> ProductoEmpresas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=127.0.0.1;Database=Test;User Id=sa;Password=Admin1506;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estado>(entity =>
        {
            entity.HasKey(e => e.EstadoId).HasName("PK__Estado__FEF86B00E3CEF9C8");

            entity.ToTable("Estado");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Nombre).HasMaxLength(150);
        });

        modelBuilder.Entity<FactorCosto>(entity =>
        {
            entity.HasKey(e => e.FactorCostoId).HasName("PK__FactorCo__1F04DB915C0DC070");

            entity.ToTable("FactorCosto");

            entity.HasIndex(e => e.Codigo, "UQ_FactorCosto_Codigo").IsUnique();

            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FechaModificacion).HasPrecision(0);
            entity.Property(e => e.Nombre).HasMaxLength(190);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.UsuarioCrea).HasMaxLength(190);
            entity.Property(e => e.UsuarioModifica).HasMaxLength(190);

            entity.HasOne(d => d.Estado).WithMany(p => p.FactorCostos)
                .HasForeignKey(d => d.EstadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FactorCosto_Estado");
        });

        modelBuilder.Entity<FactorCostoDetalle>(entity =>
        {
            entity.HasKey(e => e.FactorCostoDetalleId).HasName("PK__FactorCo__F2375E121CBDE92E");

            entity.ToTable("FactorCostoDetalle");

            entity.HasIndex(e => new { e.FactorCostoId, e.Prioridad }, "IX_FCD_Factor_Prioridad");

            entity.HasIndex(e => e.ProductoId, "IX_FCD_Producto").HasFilter("([ProductoId] IS NOT NULL)");

            entity.HasIndex(e => e.ProductoCategoriaId, "IX_FCD_ProductoCategoria").HasFilter("([ProductoCategoriaId] IS NOT NULL)");

            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FechaModificacion).HasPrecision(0);
            entity.Property(e => e.MontoFijo).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Porcentaje).HasColumnType("decimal(9, 4)");
            entity.Property(e => e.Prioridad).HasDefaultValue(1);
            entity.Property(e => e.TipoAplicacion)
                .HasMaxLength(20)
                .HasDefaultValue("PORCENTAJE");
            entity.Property(e => e.UsuarioCrea).HasMaxLength(190);
            entity.Property(e => e.UsuarioModifica).HasMaxLength(190);

            entity.HasOne(d => d.Estado).WithMany(p => p.FactorCostoDetalles)
                .HasForeignKey(d => d.EstadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FCD_Estado");

            entity.HasOne(d => d.FactorCosto).WithMany(p => p.FactorCostoDetalles)
                .HasForeignKey(d => d.FactorCostoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FCD_FactorCosto");

            entity.HasOne(d => d.ProductoCategoria).WithMany(p => p.FactorCostoDetalles)
                .HasForeignKey(d => d.ProductoCategoriaId)
                .HasConstraintName("FK_FCD_ProductoCategoria");

            entity.HasOne(d => d.Producto).WithMany(p => p.FactorCostoDetalles)
                .HasForeignKey(d => d.ProductoId)
                .HasConstraintName("FK_FCD_Producto");
        });

        modelBuilder.Entity<LogCargaFactore>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__LogCarga__5E5486484EFBAE37");

            entity.Property(e => e.ArchivoOrigen).HasMaxLength(400);
            entity.Property(e => e.EstadoEjecucion)
                .HasMaxLength(20)
                .HasDefaultValue("OK");
            entity.Property(e => e.FechaFin).HasPrecision(0);
            entity.Property(e => e.FechaInicio)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Mensaje).HasMaxLength(2000);
            entity.Property(e => e.UsuarioEjecucion).HasMaxLength(190);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.ProductoId).HasName("PK__Producto__A430AEA3D27DEEFD");

            entity.ToTable("Producto");

            entity.HasIndex(e => e.Codigo, "UQ_Producto_Codigo").IsUnique();

            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FechaModificacion).HasPrecision(0);
            entity.Property(e => e.Nombre).HasMaxLength(190);
            entity.Property(e => e.PrecioBase).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.UnidadMedida).HasMaxLength(20);
            entity.Property(e => e.UsuarioCrea).HasMaxLength(190);
            entity.Property(e => e.UsuarioModifica).HasMaxLength(190);

            entity.HasOne(d => d.Estado).WithMany(p => p.Productos)
                .HasForeignKey(d => d.EstadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_Estado");
        });

        modelBuilder.Entity<ProductoCategoriaDetalle>(entity =>
        {
            entity.HasKey(e => new { e.ProductoCategoriaId, e.ProductoId });

            entity.ToTable("ProductoCategoriaDetalle");

            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.ProductoCategoria).WithMany(p => p.ProductoCategoriaDetalles)
                .HasForeignKey(d => d.ProductoCategoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProdCatDet_ProductoCategoria");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoCategoriaDetalles)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProdCatDet_Producto");
        });

        modelBuilder.Entity<ProductoCategorium>(entity =>
        {
            entity.HasKey(e => e.ProductoCategoriaId).HasName("PK__Producto__67DB6D3F8002AB3D");

            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Nombre).HasMaxLength(190);

            entity.HasOne(d => d.Estado).WithMany(p => p.ProductoCategoria)
                .HasForeignKey(d => d.EstadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoCategoria_Estado");
        });

        modelBuilder.Entity<ProductoEmpresa>(entity =>
        {
            entity.HasKey(e => e.ProductoEmpresaId).HasName("PK__Producto__EFF713E2B5910BB6");

            entity.ToTable("ProductoEmpresa");

            entity.HasIndex(e => new { e.ProductoId, e.EmpresaId }, "UQ_ProductoEmpresa").IsUnique();

            entity.Property(e => e.CodigoExterno).HasMaxLength(100);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.NombreEmpresa).HasMaxLength(190);
            entity.Property(e => e.PrecioEmpresa).HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.Estado).WithMany(p => p.ProductoEmpresas)
                .HasForeignKey(d => d.EstadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoEmpresa_Estado");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoEmpresas)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoEmpresa_Producto");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
