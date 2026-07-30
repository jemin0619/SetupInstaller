using Microsoft.EntityFrameworkCore;
using SetupInstaller.Infrastructure.Persistence.Entities;

namespace SetupInstaller.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<AppSettingsRecord> AppSettings => Set<AppSettingsRecord>();
    public DbSet<IniValidationRuleRecord> IniValidationRules => Set<IniValidationRuleRecord>();
    public DbSet<ComboBoxMappingRecord> ComboBoxMappings => Set<ComboBoxMappingRecord>();
    public DbSet<BackupItemRecord> BackupItems => Set<BackupItemRecord>();
    public DbSet<SpecItemRecord> SpecItems => Set<SpecItemRecord>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── AppSettings ────────────────────────────────────────────────────
        modelBuilder.Entity<AppSettingsRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever(); // 항상 Id = 1

            entity.HasMany(e => e.IniValidationRules)
                  .WithOne(r => r.AppSettings)
                  .HasForeignKey(r => r.AppSettingsId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.ComboBoxMappings)
                  .WithOne(m => m.AppSettings)
                  .HasForeignKey(m => m.AppSettingsId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.BackupItems)
                  .WithOne(b => b.AppSettings)
                  .HasForeignKey(b => b.AppSettingsId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ── IniValidationRule ──────────────────────────────────────────────
        modelBuilder.Entity<IniValidationRuleRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Condition).HasMaxLength(64);
        });

        // ── ComboBoxMapping ────────────────────────────────────────────────
        modelBuilder.Entity<ComboBoxMappingRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        // ── BackupItem ─────────────────────────────────────────────────────
        modelBuilder.Entity<BackupItemRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        // ── SpecItem (자기 참조 트리) ───────────────────────────────────────
        modelBuilder.Entity<SpecItemRecord>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasMany(e => e.Children)
                  .WithOne(e => e.Parent)
                  .HasForeignKey(e => e.ParentId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.ParentId);
            entity.HasIndex(e => e.SortOrder);
        });
    }
}
