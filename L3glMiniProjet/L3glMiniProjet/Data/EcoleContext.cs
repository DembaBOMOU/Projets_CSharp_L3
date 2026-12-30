using L3glMiniProjet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace L3glMiniProjet.Data
{
    public class EcoleContext:DbContext 
    {
        public DbSet<Filiere> Filieres => Set<Filiere>();
        public DbSet<Etudiant> Etudiants => Set<Etudiant>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Lit appsettings.json, copié à côté de l'exécutable 
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string connexion = config.GetConnectionString("bdConn")
                ?? throw new InvalidOperationException(
                    "La chaîne de connexion 'bdConn' est introuvable dans appsettings.json."); 
    

            options.UseMySQL(connexion);   // fournisseur Oracle : SQL en majuscules 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Filiere>(e =>
            {
                e.Property(f => f.Nom).HasMaxLength(100).IsRequired();
                e.HasIndex(f => f.Nom).IsUnique();
                e.HasData(
                    new Filiere { Id = 1, Nom = "Informatique" },
                    new Filiere { Id = 2, Nom = "Gestion" },
                    new Filiere { Id = 3, Nom = "Réseaux" });
            });

            modelBuilder.Entity<Etudiant>(e =>
            {
                e.Property(x => x.Nom).HasMaxLength(100).IsRequired();
                e.Property(x => x.Prenom).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
                e.Property(x => x.DateNaissance).HasColumnType("date");
                e.HasIndex(x => x.Email).IsUnique();

                e.HasOne(x => x.Filiere)
                 .WithMany(f => f.Etudiants)
                 .HasForeignKey(x => x.FiliereId)
                 .OnDelete(DeleteBehavior.Restrict);   // interdit de supprimer une filière utilisée
            });
        }
    }
}
