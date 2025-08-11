using System;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationModule.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Change> Changes { get; set; }
        public DbSet<DeleteRequest> DeleteRequests { get; set; }
        public DbSet<Reactivate> Reactivates { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<AdminContact> AdminContacts { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<ForgottenPasswordRequest> ForgottenPasswordRequests { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<DefinedPermission> DefinedPermissions { get; set; }
        public DbSet<AssignedPermission> AssignedPermissions { get; set; }
        public DbSet<RemovedPermission> RemovedPermissions { get; set; }
        public DbSet<IPHistory> IPHistories { get; set; }
        public DbSet<DeviceIdentification> DeviceIdentifications { get; set; }
        public DbSet<LocationThreshold> LocationThresholds { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>()
                .HasAlternateKey(c => c.Title)
                .HasName("AlternateKey_RoleTitle");
            modelBuilder.Entity<Permission>()
                .HasAlternateKey(c => c.Title)
                .HasName("AlternateKey_PermissionTitle");
        }
    }
}