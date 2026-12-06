using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Sep2026_NL_DI.DataAccess.AppDbContextModels;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbKhstore> TbKhstores { get; set; }

    public virtual DbSet<TbStudent> TbStudents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TbKhstore>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tb_khstore");

            entity.Property(e => e.Drink)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("drink");
            entity.Property(e => e.Food)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("food");
            entity.Property(e => e.Khstoreid).HasColumnName("khstoreid");
            entity.Property(e => e.Price).HasColumnName("price");
        });

        modelBuilder.Entity<TbStudent>(entity =>
        {
            entity.ToTable("tb_student");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StudentName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("student_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
