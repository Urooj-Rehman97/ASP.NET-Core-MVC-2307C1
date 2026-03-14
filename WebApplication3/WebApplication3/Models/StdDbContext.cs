using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication3.Models;

public partial class StdDbContext : DbContext
{
    public StdDbContext()
    {
    }

    public StdDbContext(DbContextOptions<StdDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cat> Cats { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("data source=.;initial catalog=std_db;user id=sa;password=aptech; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cat__3214EC071F2073AA");

            entity.ToTable("Cat");

            entity.Property(e => e.CatDes)
                .HasMaxLength(250)
                .HasColumnName("cat_des");
            entity.Property(e => e.CatName)
                .HasMaxLength(250)
                .HasColumnName("cat_name");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Student__3214EC07297EAB6F");

            entity.ToTable("Student");

            entity.Property(e => e.Namee)
                .HasMaxLength(50)
                .HasColumnName("namee");
            entity.Property(e => e.Roll)
                .HasMaxLength(50)
                .HasColumnName("roll");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
