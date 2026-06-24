using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Streamer.Domain.Entities;

namespace Streamer.Data.Configurations;

public class FavoriteSongConfiguration : IEntityTypeConfiguration<FavoriteSong>
{
    public void Configure(EntityTypeBuilder<FavoriteSong> builder)
    {
        builder.HasKey(fs => fs.Id);
        builder.HasIndex(fs => new { fs.UserId, fs.SongId }).IsUnique();
        builder.Property(fs => fs.UserId).HasMaxLength(450).IsRequired();

        builder.HasOne(fs => fs.Song)
            .WithMany(s => s.FavoriteSongs)
            .HasForeignKey(fs => fs.SongId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
