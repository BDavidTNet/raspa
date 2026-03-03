using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ScratchManager.Infrastructure.Models;

public partial class DBContext : DbContext
{
    public DBContext()
    {
    }

    public DBContext(DbContextOptions<DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<Printer> Printers { get; set; }

    public virtual DbSet<PrintingParameter> PrintingParameters { get; set; }

    public virtual DbSet<PrizeDistribution> PrizeDistributions { get; set; }

    public virtual DbSet<Rule> Rules { get; set; }

    public virtual DbSet<Spare> Spares { get; set; }

    public virtual DbSet<SpareBatch> SpareBatches { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Client_pkey");

            entity.ToTable("Client");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Prefix).HasMaxLength(3);
        });

        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Game_pkey");

            entity.ToTable("Game");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsExpanded).HasDefaultValue(false);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Prefix).HasMaxLength(7);
            entity.Property(e => e.UploadFilePrizeDistribution).HasDefaultValue(false);

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Games)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Game_IdClient");

            entity.HasOne(d => d.IdRuleNavigation).WithMany(p => p.Games)
                .HasForeignKey(d => d.IdRule)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Game_IdRule");
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Log_pkey");

            entity.ToTable("Log");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.Action).HasMaxLength(100);
            entity.Property(e => e.DateTime).HasColumnType("timestamp without time zone");
            entity.Property(e => e.Ip).HasMaxLength(45);
            entity.Property(e => e.LogType).HasMaxLength(3);
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<Printer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Printers_pkey");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.Name).HasMaxLength(25);
        });

        modelBuilder.Entity<PrintingParameter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PrintingParameter_pkey");

            entity.ToTable("PrintingParameter");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.PrintingParameter)
                .HasForeignKey<PrintingParameter>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PrintingParameter_Id");
        });

        modelBuilder.Entity<PrizeDistribution>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PrizeDistribution_pkey");

            entity.ToTable("PrizeDistribution");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.DeliveryCity).HasMaxLength(50);
            entity.Property(e => e.DistributionCity).HasMaxLength(50);
            entity.Property(e => e.StoreCode).HasMaxLength(5);
            entity.Property(e => e.StoreName).HasMaxLength(50);
        });

        modelBuilder.Entity<Rule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Rule_pkey");

            entity.ToTable("Rule");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(20);
        });

        modelBuilder.Entity<Spare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Spare_pkey");

            entity.ToTable("Spare");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.FinalCardCode).HasMaxLength(15);
            entity.Property(e => e.InitialCardCode).HasMaxLength(15);
            entity.Property(e => e.VerifiedInterspersed).HasDefaultValue(false);
            entity.Property(e => e.VerifiedNonCompliant).HasDefaultValue(false);
            entity.Property(e => e.VerifiedReplacement).HasDefaultValue(false);

            entity.HasOne(d => d.IdSpareBatchNavigation).WithMany(p => p.Spares)
                .HasForeignKey(d => d.IdSpareBatch)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Spare_IdSpareBatch");
        });

        modelBuilder.Entity<SpareBatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SpareBatch_pkey");

            entity.ToTable("SpareBatch");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
            entity.Property(e => e.BatchType).HasMaxLength(4);
            entity.Property(e => e.Closed).HasDefaultValue(false);
            entity.Property(e => e.InPrinting).HasDefaultValue(false);
            entity.Property(e => e.Prefix).HasMaxLength(15);
            entity.Property(e => e.Printed).HasDefaultValue(false);
            entity.Property(e => e.VerifiedNonCompliant).HasDefaultValue(false);
            entity.Property(e => e.VerifiedReplacement).HasDefaultValue(false);

            entity.HasOne(d => d.IdGameNavigation).WithMany(p => p.SpareBatches)
                .HasForeignKey(d => d.IdGame)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SpareBatch_IdGame");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
