using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimulationBilet4MPA201.Models;

namespace SimulationBilet4MPA201.Configurations;

public class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.Property(x=>x.Name).IsRequired().HasMaxLength(256);
    }
}
