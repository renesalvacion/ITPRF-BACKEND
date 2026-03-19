using System;
using System.Collections.Generic;
using ITPRFBACKEND.Models;
using Microsoft.EntityFrameworkCore;

namespace ITPRFBACKEND.Data;

public partial class ItprfContext : DbContext
{
    public ItprfContext()
    {
    }

    public ItprfContext(DbContextOptions<ItprfContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ItprfProjectdevelopment> ItprfProjectdevelopments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ItprfProjectdevelopment>(entity =>
        {
            entity.Property(e => e.DevId).ValueGeneratedNever();
            entity.Property(e => e.Devname).IsFixedLength();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
