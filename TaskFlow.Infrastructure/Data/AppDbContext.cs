using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<EmployeeEntity> Employees => Set<EmployeeEntity>();
        public DbSet<LocationEntity> Locations => Set<LocationEntity>();
        public DbSet<FacilityEntity> Facilities => Set<FacilityEntity>();
        public DbSet<AssetEntity> Assets => Set<AssetEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Location entity
            modelBuilder.Entity<LocationEntity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Location).IsRequired();
                entity.HasIndex(e => e.Location).HasMethod("SPATIAL");
            });

            // Configure Facility entity
            modelBuilder.Entity<FacilityEntity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.FacilityType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Location).IsRequired();
                entity.HasIndex(e => e.Location).HasMethod("SPATIAL");
                entity.HasIndex(e => e.FacilityType);
            });

            // Configure Asset entity
            modelBuilder.Entity<AssetEntity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.AssetType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Location).IsRequired();
                entity.Property(e => e.Value).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => e.Location).HasMethod("SPATIAL");
                entity.HasIndex(e => e.AssetType);
                entity.HasIndex(e => e.Status);
            });
        }
    }
}
