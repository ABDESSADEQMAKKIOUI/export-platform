using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Models;

namespace PlateformeExport.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Cotation> Cotations { get; set; }

    public virtual DbSet<DemandesExport> DemandesExports { get; set; }

    public virtual DbSet<Produit> Produits { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Transitaire> Transitaires { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    public virtual DbSet<Commande> Commandes { get; set; }
    public virtual DbSet<CommandeLigne> CommandeLignes { get; set; }
    public virtual DbSet<HistoriqueCommande> HistoriqueCommandes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("PK__Clients__E67E1A24C83B7293");

            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Nom).HasMaxLength(150);
            entity.Property(e => e.Pays).HasMaxLength(100);
            entity.Property(e => e.Telephone).HasMaxLength(50);
        });

        modelBuilder.Entity<Cotation>(entity =>
        {
            entity.HasKey(e => e.CotationId).HasName("PK__Cotation__773AE067CACFF56C");

            entity.Property(e => e.Commentaire).HasMaxLength(500);
            entity.Property(e => e.DateCotation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Prix).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Demande).WithMany(p => p.Cotations)
                .HasForeignKey(d => d.DemandeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cotations__Deman__5CD6CB2B");

            entity.HasOne(d => d.Transitaire).WithMany(p => p.Cotations)
                .HasForeignKey(d => d.TransitaireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cotations__Trans__5DCAEF64");

            entity.HasOne(d => d.Commande).WithMany(p => p.Cotations)
                .HasForeignKey(d => d.CommandeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cotations_Commandes");
        });

        modelBuilder.Entity<DemandesExport>(entity =>
        {
            entity.HasKey(e => e.DemandeId).HasName("PK__Demandes__20C6D0D62DC1CA2E");

            entity.ToTable("DemandesExport");

            entity.Property(e => e.DateDemande)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Statut)
                .HasMaxLength(50)
                .HasDefaultValue("CrÃ©Ã©e");

            entity.HasOne(d => d.Client).WithMany(p => p.DemandesExports)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DemandesE__Clien__5629CD9C");

            entity.HasOne(d => d.Produit).WithMany(p => p.DemandesExports)
                .HasForeignKey(d => d.ProduitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DemandesE__Produ__571DF1D5");

            entity.HasOne(d => d.Utilisateur).WithMany(p => p.DemandesExports)
                .HasForeignKey(d => d.UtilisateurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DemandesE__Utili__5812160E");
        });

        modelBuilder.Entity<Produit>(entity =>
        {
            entity.HasKey(e => e.ProduitId).HasName("PK__Produits__6E79AEBC101988D2");

            entity.Property(e => e.Designation).HasMaxLength(200);
            entity.Property(e => e.Poids).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.Unite).HasMaxLength(20);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1A604C8C99");

            entity.Property(e => e.Nom).HasMaxLength(50);
        });

        modelBuilder.Entity<Transitaire>(entity =>
        {
            entity.HasKey(e => e.TransitaireId).HasName("PK__Transita__F27947B751F01238");

            entity.Property(e => e.Contact).HasMaxLength(150);
            entity.Property(e => e.Nom).HasMaxLength(150);
            entity.Property(e => e.Pays).HasMaxLength(100);
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.UtilisateurId).HasName("PK__Utilisat__6CB6ADFFBCD7A2FC");

            entity.HasIndex(e => e.Email, "UQ__Utilisat__A9D105342B1B3514").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.MotDePasse).HasMaxLength(256);
            entity.Property(e => e.Nom).HasMaxLength(100);
            entity.Property(e => e.Prenom).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.Utilisateurs)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Utilisate__RoleI__4D94879B");
        });

        modelBuilder.Entity<Commande>(entity =>
        {
            entity.HasKey(e => e.CommandeId);
            entity.Property(e => e.Statut).HasMaxLength(50).HasDefaultValue("Demande reçue");
            entity.Property(e => e.CommentaireCommercial).HasMaxLength(500);
            entity.Property(e => e.CommentaireTransport).HasMaxLength(500);
            entity.Property(e => e.CommentaireOffre).HasMaxLength(500);
            entity.Property(e => e.PrixTransport).HasColumnType("decimal(10,2)");
            entity.Property(e => e.PrixOffert).HasColumnType("decimal(10,2)");
            entity.Property(e => e.DateCommande).HasDefaultValueSql("(getdate())").HasColumnType("datetime");

            entity.HasOne(d => d.Utilisateur).WithMany()
                .HasForeignKey(d => d.UtilisateurId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Transitaire).WithMany()
                .HasForeignKey(d => d.TransitaireId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Commandes_Transitaires");
        });

        modelBuilder.Entity<CommandeLigne>(entity =>
        {
            entity.HasKey(e => e.LigneId);

            entity.HasOne(d => d.Commande).WithMany(c => c.CommandeLignes)
                .HasForeignKey(d => d.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Produit).WithMany()
                .HasForeignKey(d => d.ProduitId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<HistoriqueCommande>(entity =>
        {
            entity.HasKey(e => e.HistoriqueId);
            entity.Property(e => e.NouveauStatut).HasMaxLength(100).IsRequired();
            entity.Property(e => e.AncienStatut).HasMaxLength(100);
            entity.Property(e => e.ModifiePar).HasMaxLength(200).IsRequired();
            entity.Property(e => e.DateModification).HasDefaultValueSql("(getdate())").HasColumnType("datetime");

            entity.HasOne(d => d.Commande).WithMany()
                .HasForeignKey(d => d.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
