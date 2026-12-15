using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PFM.Backend.Data.Models.Base;

namespace PFM.Backend.Data.Configurations;

/// <summary>
/// Shared configuration for all entities deriving from <see cref="BaseModel"/>.
/// Entity configurations inherit from this and call <c>base.Configure(builder)</c>.
/// </summary>
public abstract class BaseModelConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : BaseModel
{
    /// <summary>
    /// Stores timestamps as UTC truncated to whole seconds, and marks them as UTC when read back
    /// (SQLite stores dates as text, so the DateTimeKind would otherwise be lost).
    /// </summary>
    private static readonly ValueConverter<DateTime, DateTime> UtcSecondsConverter = new(
        v => TruncateToSeconds(v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : v),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(e => e.Id);

        // Default only applies on INSERT when no value is supplied (e.g. raw SQL inserts).
        builder.Property(e => e.CreatedAtUtc)
            .HasConversion(UtcSecondsConverter)
            .HasPrecision(0) // Precision(0) stores hours, minutes, and seconds
            .HasDefaultValueSql("CURRENT_TIMESTAMP"); // In SQLite, this is UTC. Other databases may need to adjust this.

        builder.Property(e => e.UpdatedAtUtc)
            .HasConversion(UtcSecondsConverter)
            .HasPrecision(0) // Precision(0) stores hours, minutes, and seconds
            .HasDefaultValueSql("CURRENT_TIMESTAMP"); // In SQLite, this is UTC. Other databases may need to adjust this.
    }

    private static DateTime TruncateToSeconds(DateTime value) =>
        new(value.Ticks - value.Ticks % TimeSpan.TicksPerSecond, value.Kind);
}
