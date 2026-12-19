using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Sep2026.SwanHtetSoe.WalletShop.Database.Models;

public partial class WalletShopDbContext : DbContext
{
    public WalletShopDbContext(DbContextOptions<WalletShopDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DailyLoginClaim> DailyLoginClaims { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Wallet> Wallets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DailyLoginClaim>(entity =>
        {
            entity.HasIndex(e => new { e.UserCode, e.ClaimDate }, "UQ_DailyLoginClaims_UserCode_ClaimDate").IsUnique();

            entity.Property(e => e.UserCode).HasMaxLength(20);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.SaleId).HasName("PK__Sales__1EE3C3FFB929E9C2");

            entity.Property(e => e.ProductCode).HasMaxLength(20);
            entity.Property(e => e.SaleDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.WalletName).HasMaxLength(100);

            entity.HasOne(d => d.User).WithMany(p => p.Sales)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Sales_Users");

            entity.HasOne(d => d.Wallet).WithMany(p => p.Sales)
                .HasForeignKey(d => d.WalletId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Wallets");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.HasIndex(e => e.UserCode, "UQ_Users_UserCode").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Mobile).HasMaxLength(20);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.UserCode).HasMaxLength(20);
        });

        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Wallets__3214EC078C201F0B");

            entity.HasIndex(e => e.ProductCode, "UQ__Wallets__2F4E024F64B1E390").IsUnique();

            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductCode).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
