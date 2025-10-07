using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;


namespace UserManagement.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options) :base(options) {



        }
      private readonly AppDbContext appDbContext;

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<UserSession> Sessions { get; set; }
        public DbSet<Product> Products { get; set; }
       public  DbSet<Category> Categories { get; set; }

        public  async Task<List<User>> GetAllActiveUsers()
        {
            return await appDbContext.Users.Include(u=>u.Role).Where(u=>u.IsActive).OrderBy(u=>u.Username).ToListAsync();
        }
        public async Task <int> GetLastConnection()
        {
            return await appDbContext.Users.Where(u => u.LastLoginAt >= new DateTime(2025, 09, 01)).CountAsync();
        }
      
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ConfigureUser(modelBuilder);
            ConfigureRole(modelBuilder);
            ConfigureAuditLog(modelBuilder);
           ConfigureUserSession(modelBuilder);
            ConfigureProduct(modelBuilder);
           


            // Seed Data 
            SeedData(modelBuilder);
        
        

    }
        private void ConfigureProduct(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(e => e.CategoryId).IsUnique();

                entity.HasOne(u => u.Category)
                    .WithMany(r => r.Products)
                    .HasForeignKey(u => u.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            }
                );


        }
       
        private void ConfigureUserSession(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserSession>(entity =>
            {
                entity.HasIndex(e => e.UserId).IsUnique();
             

            }
                );

           
        }
        
        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                // Index unique sur Username 
                entity.HasIndex(u => u.Username)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Username");

                // Index unique sur Email 
                entity.HasIndex(u => u.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email");

                // Configuration de la relation avec Role 
                entity.HasOne(u => u.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(u => u.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Valeurs par défaut 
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
            // Seed des rôles 
            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    Id = 1,
                    Name = "Admin",
                    Description = "Administrator with full access",
                    CreatedAt = new DateTime(2025, 01, 01)
                },
                new Role
                {
                    Id = 2,
                    Name = "User",
                    Description = "Standard user with limitedaccess", 
                    CreatedAt = new DateTime(2025, 01, 01)
                },
                new Role
                {
                    Id = 3,
                    Name = "Manager",
                    Description = "Manager with elevated privileges", 
                    CreatedAt = new DateTime(2025, 01, 01)
                }
            );

            // Seed d'un utilisateur admin par défaut 
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash ="Admin03",
                    FirstName = "System",
                    LastName = "Administrator",
                    RoleId = 1,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 01, 01)
                }
            );
        }

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override async Task<int>SaveChangesAsync(CancellationToken cancellationToken = default)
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
                    entity.CreatedAt = new DateTime(2025, 01, 01);
                }
                else
                {
                    entity.UpdatedAt = new DateTime(2025, 01, 01);
                }
            }
        }

    }
}
