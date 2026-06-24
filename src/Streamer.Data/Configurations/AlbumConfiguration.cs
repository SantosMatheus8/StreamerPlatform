using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Streamer.Domain.Entities;

namespace Streamer.Data.Configurations;

public class AlbumConfiguration : IEntityTypeConfiguration<Album>
{
    public void Configure(EntityTypeBuilder<Album> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Title).HasMaxLength(200).IsRequired();
        builder.Property(a => a.CoverUrl).HasMaxLength(500);

        builder.HasOne(a => a.Band)
            .WithMany(b => b.Albums)
            .HasForeignKey(a => a.BandId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new Album { Id = 1, Title = "Master of Puppets", ReleaseYear = 1986, BandId = 1, CoverUrl = "/images/masterofpuppets.jpg" },
            new Album { Id = 2, Title = "The Black Album", ReleaseYear = 1991, BandId = 1, CoverUrl = "/images/blackalbum.jpg" },
            new Album { Id = 3, Title = "The Dark Side of the Moon", ReleaseYear = 1973, BandId = 2, CoverUrl = "/images/darksideofthemoon.jpg" },
            new Album { Id = 4, Title = "The Wall", ReleaseYear = 1979, BandId = 2, CoverUrl = "/images/thewall.jpg" },
            new Album { Id = 5, Title = "Led Zeppelin IV", ReleaseYear = 1971, BandId = 3, CoverUrl = "/images/ledzeppeliniv.jpg" },
            new Album { Id = 6, Title = "Nevermind", ReleaseYear = 1991, BandId = 4, CoverUrl = "/images/nevermind.jpg" },
            new Album { Id = 7, Title = "A Night at the Opera", ReleaseYear = 1975, BandId = 5, CoverUrl = "/images/anightattheopera.jpg" }
        );
    }
}
