using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Streamer.Domain.Entities;

namespace Streamer.Data.Configurations;

public class BandConfiguration : IEntityTypeConfiguration<Band>
{
    public void Configure(EntityTypeBuilder<Band> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Name).HasMaxLength(200).IsRequired();
        builder.Property(b => b.Description).HasMaxLength(1000);
        builder.Property(b => b.ImageUrl).HasMaxLength(500);
        builder.HasIndex(b => b.Name);

        builder.HasData(
            new Band { Id = 1, Name = "Metallica", Description = "Thrash metal band from Los Angeles", ImageUrl = "/images/metallica.jpg" },
            new Band { Id = 2, Name = "Pink Floyd", Description = "Progressive rock band from London", ImageUrl = "/images/pinkfloyd.jpg" },
            new Band { Id = 3, Name = "Led Zeppelin", Description = "Rock band from London", ImageUrl = "/images/ledzeppelin.jpg" },
            new Band { Id = 4, Name = "Nirvana", Description = "Grunge band from Aberdeen", ImageUrl = "/images/nirvana.jpg" },
            new Band { Id = 5, Name = "Queen", Description = "Rock band from London", ImageUrl = "/images/queen.jpg" }
        );
    }
}
