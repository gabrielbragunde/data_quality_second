using DataQuality.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataQuality.Infrastructure.Data;

public class DataQualityDbContext : DbContext
{
    public DataQualityDbContext(DbContextOptions<DataQualityDbContext> options) : base(options)
    {
    }

    public DbSet<FixedIncomePosition> FixedIncomePositions { get; set; } = null!;
    public DbSet<HistoricalPosition> HistoricalPositions { get; set; } = null!;
    public DbSet<DivergenceRecord> DivergenceRecords { get; set; } = null!;
    public DbSet<ValidationParameter> ValidationParameters { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FixedIncomePosition>(entity =>
        {
            entity.ToTable("FixedIncomePositions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Indexer).HasMaxLength(50).IsRequired();
            entity.Property(e => e.CurvePrice).HasPrecision(18, 6);
            entity.Property(e => e.MarketPrice).HasPrecision(18, 6);
            entity.Property(e => e.CurveInterestRate).HasPrecision(18, 6);
            entity.Property(e => e.MarketInterestRate).HasPrecision(18, 6);
            
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => new { e.Type, e.Indexer, e.MaturityDate });
        });

        modelBuilder.Entity<HistoricalPosition>(entity =>
        {
            entity.ToTable("HistoricalPositions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Indexer).HasMaxLength(50).IsRequired();
            entity.Property(e => e.CurvePrice).HasPrecision(18, 6);
            entity.Property(e => e.MarketPrice).HasPrecision(18, 6);
            entity.Property(e => e.CurveInterestRate).HasPrecision(18, 6);
            entity.Property(e => e.MarketInterestRate).HasPrecision(18, 6);
            
            entity.HasIndex(e => new { e.Type, e.Indexer, e.MaturityDate });
            entity.HasIndex(e => e.CreatedAt);
        });

        modelBuilder.Entity<DivergenceRecord>(entity =>
        {
            entity.ToTable("DivergenceRecords");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PositionData).HasColumnType("jsonb");
            entity.Property(e => e.HistoricalData).HasColumnType("jsonb");
            entity.Property(e => e.LLMResponse).HasColumnType("text");
            
            entity.HasIndex(e => e.CreatedAt);
        });

        modelBuilder.Entity<ValidationParameter>(entity =>
        {
            entity.ToTable("ValidationParameters");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ParameterKey).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ParameterValue).HasMaxLength(500).IsRequired();
            
            entity.HasIndex(e => e.ParameterKey).IsUnique();
        });
    }
}
