using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace cs_VXGITJ.Models;

public partial class TakaritoContext : DbContext
{
    public TakaritoContext()
    {
    }

    public TakaritoContext(DbContextOptions<TakaritoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Berles> Berles { get; set; }

    public virtual DbSet<Eszkoz> Eszkoz { get; set; }

    public virtual DbSet<EszkozTipus> EszkozTipus { get; set; }

    public virtual DbSet<Lako> Lako { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:takaritoeszkoz-rankasz.database.windows.net,1433;Initial Catalog=TakaritoeszkozDB;User ID=takaritoadmin;Password=Newt1104;Encrypt=True;TrustServerCertificate=False;Connection Timeout=120;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Berles>(entity =>
        {
            entity.HasKey(e => e.BerlesId).HasName("PK__Berles__9ABD0D867999711E");

            entity.HasOne(d => d.Eszkoz).WithMany(p => p.Berles)
                .HasForeignKey(d => d.EszkozId)
                .HasConstraintName("FK_Berles_Eszkoz");

            entity.HasOne(d => d.Lako).WithMany(p => p.Berles)
                .HasForeignKey(d => d.LakoId)
                .HasConstraintName("FK_Berles_Lako");
        });

        modelBuilder.Entity<Eszkoz>(entity =>
        {
            entity.HasKey(e => e.EszkozId).HasName("PK__Eszkoz__DC9AFB3D0322B3C2");

            entity.HasIndex(e => e.Leltarszam, "UQ_Eszkoz_Leltarszam").IsUnique();

            entity.Property(e => e.Leltarszam).HasMaxLength(10);
            entity.Property(e => e.Nev).HasMaxLength(100);

            entity.HasOne(d => d.Tipus).WithMany(p => p.Eszkoz)
                .HasForeignKey(d => d.TipusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Eszkoz_Tipus");
        });

        modelBuilder.Entity<EszkozTipus>(entity =>
        {
            entity.HasKey(e => e.TipusId).HasName("PK__EszkozTi__CDF975A60767B3B8");

            entity.HasIndex(e => e.Nev, "UQ_EszkozTipus_Nev").IsUnique();

            entity.Property(e => e.Nev).HasMaxLength(50);
        });

        modelBuilder.Entity<Lako>(entity =>
        {
            entity.HasKey(e => e.LakoId).HasName("PK__Lako__3D203619E506750D");

            entity.HasIndex(e => e.Email, "UQ_Lako_Email").IsUnique();

            entity.Property(e => e.BekoltozesDatum).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nev).HasMaxLength(100);
            entity.Property(e => e.Szobaszam).HasMaxLength(10);
            entity.Property(e => e.Telefon).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
