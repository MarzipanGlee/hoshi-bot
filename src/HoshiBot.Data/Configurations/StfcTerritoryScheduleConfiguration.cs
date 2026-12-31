using HoshiBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HoshiBot.Data.Configurations;

public class StfcTerritoryScheduleConfiguration : IEntityTypeConfiguration<StfcTerritorySchedule>
{
    public void Configure(EntityTypeBuilder<StfcTerritorySchedule> builder)
    {
        builder.HasKey(s => new { s.TerritoryId, s.RegionId });

        builder.HasOne(s => s.Territory)
            .WithMany(t => t.Schedules)
            .HasForeignKey(s => s.TerritoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Region)
            .WithMany()
            .HasForeignKey(s => s.RegionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
