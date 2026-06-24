using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Streamer.Domain.Entities;
using Streamer.Domain.Enums;

namespace Streamer.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Price).HasColumnType("decimal(10,2)");
        builder.Property(p => p.Description).HasMaxLength(500);

        builder.HasData(
            new Plan { Id = 1, Name = "Free", Type = PlanType.Free, Price = 0m, DurationDays = 0, Description = "Basic plan with limited features" },
            new Plan { Id = 2, Name = "Premium", Type = PlanType.Premium, Price = 19.90m, DurationDays = 30, Description = "Full access to all songs and features" },
            new Plan { Id = 3, Name = "Family", Type = PlanType.Family, Price = 34.90m, DurationDays = 30, Description = "Premium for up to 5 family members" }
        );
    }
}
