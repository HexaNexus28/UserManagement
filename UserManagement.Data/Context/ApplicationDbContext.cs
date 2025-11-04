using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;


    namespace UserManagement.Data.Context
    {
        public class ApplicationDbContext : DbContext
        {
            // Constructeur avec injection des options
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }

            // DbSet : représente une table dans la BD
            public DbSet<User> Users { get; set; }
            public DbSet<Role> Roles { get; set; }
            public DbSet<AuditLog> AuditLogs { get; set; }

            public DbSet<Inscription> Inscriptions { get; set; }

            // Configuration du modèle avec Fluent API
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Appel des méthodes de configuration
                ConfigureUser(modelBuilder);
                ConfigureRole(modelBuilder);
                ConfigureAuditLog(modelBuilder);
                ConfigureInscription(modelBuilder);
                ConfigureEvenement(modelBuilder); 
                ConfigureAdresse(modelBuilder);
            // Insertion de données initiales
            SeedData(modelBuilder);
            }


        //Partie de Pierre 

        private void ConfigureInscription(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Inscription>();

            entity.HasKey(u => u.Id);

            entity.Property(u => u.DateInscription)
                  .IsRequired();

            entity.Property(u => u.MontantPaye)
                  .IsRequired();

            
            entity.HasOne(u => u.Evenement)
                 .WithMany(at => at.Inscriptions)
                 .HasForeignKey(at => at.EvenementId);
            entity.HasOne(u => u.User)
                 .WithMany(at => at.Inscriptions)
                 .HasForeignKey(at => at.UserId)
                 .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(u => u.Billets)
                .WithOne(at=>at.Inscription)
                .HasForeignKey(at => at.InscriptionId)
                .OnDelete(DeleteBehavior.Restrict);

        }
        private void ConfigureEvenement(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Evenement>();

            entity.HasKey(u => u.Id);

           

            entity.Property(u => u.DateDebut)
                  .IsRequired();


            entity.HasOne(u => u.Organisateur)
                 .WithMany(at => at.Evenements)
                 .HasForeignKey(at => at.OrganisateurId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(u => u.Adress)
                 .WithOne(at => at.Evenement) 
                 .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(u => u.Category)
               .WithMany(at => at.Evenements)
               .HasForeignKey(at => at.CategoryId);

            entity.HasMany(u => u.Commentaires)
                .WithOne(at => at.Evenement)
                .HasForeignKey(at => at.EventId)
                .OnDelete(DeleteBehavior.Restrict);

       
            entity.HasMany(u => u.Inscriptions)
                .WithOne(at => at.Evenement)
                .HasForeignKey(at => at.EvenementId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        private void ConfigureAdresse(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Adress>();

            entity.HasKey(u => u.Id);

            entity.HasOne(u => u.Evenement)
                 .WithOne(at => at.Adress)
                 .OnDelete(DeleteBehavior.Restrict); ;
                 
            entity.HasOne(u => u.User)
                 .WithMany(at => at.Adresses)
                 .HasForeignKey(at => at.UserId)
                 .OnDelete(DeleteBehavior.Restrict);

           

        }
        private void ConfigureUser(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<User>(entity =>
                {
                    // Créer un index unique sur Username
                    entity.HasIndex(u => u.Username)
                        .IsUnique()
                        .HasDatabaseName("IX_Users_Username");

                    // Créer un index unique sur Email
                    entity.HasIndex(u => u.Email)
                        .IsUnique()
                        .HasDatabaseName("IX_Users_Email");

                    // Configurer la relation avec Role
                    entity.HasOne(u => u.Role)           // Un User a un Role
                        .WithMany(r => r.Users)          // Un Role a plusieurs Users
                        .HasForeignKey(u => u.RoleId)    // Via RoleId
                        .OnDelete(DeleteBehavior.Restrict); // Empêcher la suppression en cascade

                    entity.HasMany(u => u.Evenements)           // Un User a un Role
                       .WithOne(r => r.Organisateur)          // Un Role a plusieurs Users
                       .HasForeignKey(u => u.OrganisateurId)    // Via RoleId
                       .OnDelete(DeleteBehavior.Restrict);

                    entity.HasMany(u => u.Billets)           // Un User a un Role
                     .WithOne(r => r.User)          // Un Role a plusieurs Users
                     .HasForeignKey(u => u.UserId)    // Via RoleId
                     .OnDelete(DeleteBehavior.Restrict);
                    entity.Property(u => u.CreatedAt)
                        .HasDefaultValueSql("GETUTCDATE()");

                    entity.Property(u => u.IsActive)
                        .HasDefaultValue(true);
                });
            }

            private void ConfigureRole(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Role>(entity =>
                {
                    entity.HasIndex(r => r.Name)
                        .IsUnique()
                        .HasDatabaseName("IX_Roles_Name");

                    entity.Property(r => r.CreatedAt)
                        .HasDefaultValueSql("GETUTCDATE()");
                });
            }

            private void ConfigureAuditLog(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<AuditLog>(entity =>
                {
                    // Index pour améliorer les performances de recherche
                    entity.HasIndex(a => a.EntityName)
                        .HasDatabaseName("IX_AuditLogs_EntityName");

                    entity.HasIndex(a => a.Timestamp)
                        .HasDatabaseName("IX_AuditLogs_Timestamp");

                    entity.Property(a => a.Timestamp)
                        .HasDefaultValueSql("GETUTCDATE()");
                });
            }

            private void SeedData(ModelBuilder modelBuilder)
            {
                // Insérer des rôles par défaut
                modelBuilder.Entity<Role>().HasData(
                    new Role
                    {
                        Id = 1,
                        Name = "Admin",
                        Description = "Administrator with full access",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        Id = 2,
                        Name = "User",
                        Description = "Standard user with limited access",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        Id = 3,
                        Name = "Manager",
                        Description = "Manager with elevated privileges",
                        CreatedAt = DateTime.UtcNow
                    }
                );

                // Insérer un utilisateur admin par défaut
                modelBuilder.Entity<User>().HasData(
                    new User
                    {
                        Id = 1,
                        Username = "admin",
                        Email = "admin@example.com",
                        // Note: En production, utiliser BCrypt pour hasher
                        PasswordHash = "hashed_password_here", // Remplacer par BCrypt.Net.BCrypt.HashPassword("Admin@123")
                        FirstName = "System",
                        LastName = "Administrator",
                        RoleId = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                );
            }

            // Override SaveChanges pour mettre à jour automatiquement les timestamps
            public override int SaveChanges()
            {
                UpdateTimestamps();
                return base.SaveChanges();
            }

            public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            {
                UpdateTimestamps();
                return await base.SaveChangesAsync(cancellationToken);
            }

            private void UpdateTimestamps()
            {
                var entries = ChangeTracker.Entries()
                    .Where(e => e.Entity is User &&
                               (e.State == EntityState.Added || e.State == EntityState.Modified));

                foreach (var entry in entries)
                {
                    var entity = (User)entry.Entity;

                    if (entry.State == EntityState.Added)
                    {
                        entity.CreatedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        entity.UpdatedAt = DateTime.UtcNow;
                    }
                }
            }
        }
    }

