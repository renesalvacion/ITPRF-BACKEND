using System;
using System.Collections.Generic;
using ITPRFBACKEND.NewModels;
using Microsoft.EntityFrameworkCore;

namespace ITPRFBACKEND.Models;

public partial class ItprfContext : DbContext
{
    public ItprfContext()
    {
    }

    public ItprfContext(DbContextOptions<ItprfContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ItprfAttachment> ItprfAttachments { get; set; }

    public virtual DbSet<ItprfProjectapproval> ItprfProjectapprovals { get; set; }

    public virtual DbSet<ItprfRequest> ItprfRequests { get; set; }
    public virtual DbSet<ItprfProjectdeveloper> ItprfProjectdevelopers { get; set; }

    public virtual DbSet<ItprfProjectdevelopment> ItprfProjectdevelopment {  get; set; }
    public virtual DbSet<ItprfApprover> ItprfApprovers { get; set; }
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-59E07KMC\\SQLEXPRESS01;Database=ITPRF;User Id=itprf;Password=renerene123;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ItprfAttachment>(entity =>
        {
            entity.HasKey(e => e.Attachmentid).HasName("PK__itprf_at__C416B9B90CE35E73");

            entity.Property(e => e.Uploadedat).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Itprf).WithMany(p => p.ItprfAttachments).HasConstraintName("FK_ITPRF_Attachments");
        });

        modelBuilder.Entity<ItprfProjectapproval>(entity =>
        {
            entity.HasKey(e => e.Pmid).HasName("PK__itprf_pr__412600BA95A09FA4");

            entity.Property(e => e.Projectstatus).HasDefaultValue("Pending");

            entity.HasOne(d => d.Itprf).WithMany(p => p.ItprfProjectapprovals).HasConstraintName("FK_ITPRF_prjectapproval");
        });

        modelBuilder.Entity<ItprfRequest>(entity =>
        {
            entity.HasKey(e => e.Itprfid).HasName("PK__itprf_re__3F698E2242D4DFBE");

            entity.Property(e => e.Createdat).HasDefaultValueSql("(getdate())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
