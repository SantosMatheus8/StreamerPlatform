using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Streamer.Domain.Entities;

namespace Streamer.Data.Configurations;

public class FavoriteBandConfiguration : IEntityTypeConfiguration<FavoriteBand>
{
    public void Configure(EntityTypeBuilder<FavoriteBand> builder)
    {
        builder.HasKey(fb => fb.Id);
        builder.HasIndex(fb => new { fb.UserId, fb.BandId }).IsUnique();
        builder.Property(fb => fb.UserId).HasMaxLength(450).IsRequired();

        builder.HasOne(fb => fb.Band)
            .WithMany(b => b.FavoriteBands)
            .HasForeignKey(fb => fb.BandId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
