using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CrudApplication.Models;

public partial class DataBaseFirstContext : DbContext
{
    public DataBaseFirstContext()
    {
    }

    public DataBaseFirstContext(DbContextOptions<DataBaseFirstContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { 
    }
#warning 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employee");

            entity.Property(e => e.Id)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("ID");
            entity.Property(e => e.Designation)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Name)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Salary)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StdId);

            entity.ToTable("Student");

            entity.Property(e => e.StdId)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Std_Id");
            entity.Property(e => e.Semester)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.StdEmail)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Std_Email");
            entity.Property(e => e.StdName)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("Std_Name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
