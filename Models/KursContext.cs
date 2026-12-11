using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace kursovaya2._0.Models;

public partial class KursContext : DbContext
{
    public KursContext()
    {
    }

    public KursContext(DbContextOptions<KursContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AllInfo> AllInfos { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Shipment> Shipments { get; set; }

    public virtual DbSet<Storehouse> Storehouses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5433;Username=postgres;Password=080806080806;Database=kurs");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AllInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("all_info");

            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .HasColumnName("address");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(30)
                .HasColumnName("customer_name");
            entity.Property(e => e.Manager)
                .HasMaxLength(30)
                .HasColumnName("manager");
            entity.Property(e => e.Measure)
                .HasMaxLength(10)
                .HasColumnName("measure");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.ShipmentCode).HasColumnName("shipment_code");
            entity.Property(e => e.ShipmentDate).HasColumnName("shipment_date");
            entity.Property(e => e.StorehouseId).HasColumnName("storehouse_id");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("customers_pkey");

            entity.ToTable("customers");

            entity.Property(e => e.CustomerId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("customer_id");
            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .HasColumnName("address");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(30)
                .HasColumnName("customer_name");
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasKey(e => new { e.StorehouseId, e.ShipmentCode }).HasName("shipment_pkey");

            entity.ToTable("shipment");

            entity.Property(e => e.StorehouseId).HasColumnName("storehouse_id");
            entity.Property(e => e.ShipmentCode).HasColumnName("shipment_code");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.Measure)
                .HasMaxLength(10)
                .HasDefaultValueSql("'шт'::character varying")
                .HasColumnName("measure");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.ShipmentDate).HasColumnName("shipment_date");

            entity.HasOne(d => d.Customer).WithMany(p => p.Shipments)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("shipment_customer_id_fkey");

            entity.HasOne(d => d.Storehouse).WithMany(p => p.Shipments)
                .HasForeignKey(d => d.StorehouseId)
                .HasConstraintName("shipment_storehouse_id_fkey");
        });

        modelBuilder.Entity<Storehouse>(entity =>
        {
            entity.HasKey(e => e.StorehouseId).HasName("storehouses_pkey");

            entity.ToTable("storehouses");

            entity.Property(e => e.StorehouseId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("storehouse_id");
            entity.Property(e => e.Manager)
                .HasMaxLength(30)
                .HasColumnName("manager");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
