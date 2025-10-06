using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DFA.Models;

public partial class DfaContext : DbContext
{
    public DfaContext()
    {
    }

    public DfaContext(DbContextOptions<DfaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { 
    if (!optionsBuilder.IsConfigured)
        {
           
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.ClAss).HasColumnName("ClASS");
            entity.Property(e => e.Marks)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MARKS");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
