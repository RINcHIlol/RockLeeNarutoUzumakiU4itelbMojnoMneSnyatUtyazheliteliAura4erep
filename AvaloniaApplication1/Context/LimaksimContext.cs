using System;
using System.Collections.Generic;
using AvaloniaApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaApplication1.Context;

public partial class LimaksimContext : DbContext
{
    public LimaksimContext()
    {
    }

    public LimaksimContext(DbContextOptions<LimaksimContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Coupon> Coupons { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=89.111.171.91; Database=limaksim; Username=limaksim; Password=123321");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("coupon_pk");

            entity.ToTable("Coupon");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('coupon_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.AddresCoupon).HasColumnName("addres_coupon");
            entity.Property(e => e.AmountCoupon).HasColumnName("amount_coupon");
            entity.Property(e => e.CodeCoupon).HasColumnName("code_coupon");
            entity.Property(e => e.CompositionOrderCoupon).HasColumnName("composition_order_coupon");
            entity.Property(e => e.DataOrderCoupon).HasColumnName("data_order_coupon");

            entity.HasMany(d => d.IdCustomers).WithMany(p => p.IdCoupons)
                .UsingEntity<Dictionary<string, object>>(
                    "CouponCustomer",
                    r => r.HasOne<Customer>().WithMany()
                        .HasForeignKey("IdCustomer")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("coupon_customer_customer_fk"),
                    l => l.HasOne<Coupon>().WithMany()
                        .HasForeignKey("IdCoupon")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("coupon_customer_coupon_fk"),
                    j =>
                    {
                        j.HasKey("IdCoupon", "IdCustomer").HasName("coupon_customer_pk");
                        j.ToTable("Coupon_Customer");
                        j.IndexerProperty<int>("IdCoupon")
                            .ValueGeneratedOnAdd()
                            .HasColumnName("id_coupon");
                        j.IndexerProperty<int>("IdCustomer")
                            .ValueGeneratedOnAdd()
                            .HasColumnName("id_customer");
                    });
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("customer_pk");

            entity.ToTable("Customer");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Login).HasColumnName("login");
            entity.Property(e => e.NameCustomer).HasColumnName("name_customer");
            entity.Property(e => e.Password).HasColumnName("password");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("product_pk");

            entity.ToTable("Product");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('\"Store_id_seq\"'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.CostProduct).HasColumnName("cost_product");
            entity.Property(e => e.DescriptionProduct).HasColumnName("description_product");
            entity.Property(e => e.ImageProduct).HasColumnName("image_product");
            entity.Property(e => e.NameProduct).HasColumnName("name_product");

            entity.HasMany(d => d.IdCoupons).WithMany(p => p.IdProducts)
                .UsingEntity<Dictionary<string, object>>(
                    "ProductCoupon",
                    r => r.HasOne<Coupon>().WithMany()
                        .HasForeignKey("IdCoupon")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("product_coupon_coupon_fk"),
                    l => l.HasOne<Product>().WithMany()
                        .HasForeignKey("IdProduct")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("product_coupon_product_fk"),
                    j =>
                    {
                        j.HasKey("IdProduct", "IdCoupon").HasName("product_coupon_pk");
                        j.ToTable("Product_Coupon");
                        j.IndexerProperty<int>("IdProduct")
                            .ValueGeneratedOnAdd()
                            .HasColumnName("id_product");
                        j.IndexerProperty<int>("IdCoupon")
                            .ValueGeneratedOnAdd()
                            .HasColumnName("id_coupon");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
