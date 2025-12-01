using ApiNet10.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiNet10.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Acquisition> Acquisitions { get; set; }
    public DbSet<AcquisitionHistory> AcquisitionHistory { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Acquisition entity
        modelBuilder.Entity<Acquisition>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Budget)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.UnitValue)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.TotalValue)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.Unit)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.ServiceType)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Provider)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Documentation)
                .IsRequired()
                .HasMaxLength(500);
            
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.AcquisitionDate);
        });

        // Configure AcquisitionHistory entity
        modelBuilder.Entity<AcquisitionHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Budget)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.UnitValue)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.TotalValue)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.Unit)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.ServiceType)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Provider)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Documentation)
                .IsRequired()
                .HasMaxLength(500);
            
            entity.Property(e => e.ChangeType)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.HasOne(e => e.Acquisition)
                .WithMany(a => a.History)
                .HasForeignKey(e => e.AcquisitionId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => e.AcquisitionId);
            entity.HasIndex(e => e.ChangeDate);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<Acquisition>();
        
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.Now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.Now;
            }
        }
        
        return base.SaveChangesAsync(cancellationToken);
    }
}
