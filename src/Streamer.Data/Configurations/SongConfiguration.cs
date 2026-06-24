using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Streamer.Domain.Entities;

namespace Streamer.Data.Configurations;

public class SongConfiguration : IEntityTypeConfiguration<Song>
{
    public void Configure(EntityTypeBuilder<Song> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Title).HasMaxLength(200).IsRequired();
        builder.Property(s => s.AudioBlobName).HasMaxLength(500);
        builder.Property(s => s.AudioUrl).HasMaxLength(1000);
        builder.HasIndex(s => s.Title);

        builder.HasOne(s => s.Album)
            .WithMany(a => a.Songs)
            .HasForeignKey(s => s.AlbumId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            // Master of Puppets
            new Song { Id = 1, Title = "Battery", DurationSeconds = 312, TrackNumber = 1, AlbumId = 1 },
            new Song { Id = 2, Title = "Master of Puppets", DurationSeconds = 515, TrackNumber = 2, AlbumId = 1 },
            new Song { Id = 3, Title = "Welcome Home (Sanitarium)", DurationSeconds = 387, TrackNumber = 3, AlbumId = 1 },
            // The Black Album
            new Song { Id = 4, Title = "Enter Sandman", DurationSeconds = 331, TrackNumber = 1, AlbumId = 2 },
            new Song { Id = 5, Title = "Nothing Else Matters", DurationSeconds = 388, TrackNumber = 8, AlbumId = 2 },
            new Song { Id = 6, Title = "The Unforgiven", DurationSeconds = 387, TrackNumber = 4, AlbumId = 2 },
            // The Dark Side of the Moon
            new Song { Id = 7, Title = "Money", DurationSeconds = 382, TrackNumber = 6, AlbumId = 3 },
            new Song { Id = 8, Title = "Time", DurationSeconds = 413, TrackNumber = 4, AlbumId = 3 },
            new Song { Id = 9, Title = "Breathe", DurationSeconds = 169, TrackNumber = 2, AlbumId = 3 },
            // The Wall
            new Song { Id = 10, Title = "Another Brick in the Wall", DurationSeconds = 239, TrackNumber = 5, AlbumId = 4 },
            new Song { Id = 11, Title = "Comfortably Numb", DurationSeconds = 382, TrackNumber = 22, AlbumId = 4 },
            // Led Zeppelin IV
            new Song { Id = 12, Title = "Stairway to Heaven", DurationSeconds = 482, TrackNumber = 4, AlbumId = 5 },
            new Song { Id = 13, Title = "Black Dog", DurationSeconds = 296, TrackNumber = 1, AlbumId = 5 },
            new Song { Id = 14, Title = "Rock and Roll", DurationSeconds = 220, TrackNumber = 2, AlbumId = 5 },
            // Nevermind
            new Song { Id = 15, Title = "Smells Like Teen Spirit", DurationSeconds = 301, TrackNumber = 1, AlbumId = 6 },
            new Song { Id = 16, Title = "Come as You Are", DurationSeconds = 219, TrackNumber = 3, AlbumId = 6 },
            new Song { Id = 17, Title = "Lithium", DurationSeconds = 257, TrackNumber = 5, AlbumId = 6 },
            // A Night at the Opera
            new Song { Id = 18, Title = "Bohemian Rhapsody", DurationSeconds = 355, TrackNumber = 11, AlbumId = 7 },
            new Song { Id = 19, Title = "Love of My Life", DurationSeconds = 219, TrackNumber = 9, AlbumId = 7 },
            new Song { Id = 20, Title = "You're My Best Friend", DurationSeconds = 170, TrackNumber = 4, AlbumId = 7 }
        );
    }
}
