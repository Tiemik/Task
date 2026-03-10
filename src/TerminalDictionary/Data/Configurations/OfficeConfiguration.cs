using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TerminalDictionary.Entities;

namespace TerminalDictionary.Data.Configurations;

public class OfficeConfiguration : IEntityTypeConfiguration<Office>
{
    public void Configure(EntityTypeBuilder<Office> builder)
    {
        builder.ToTable("offices");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.HasIndex(x => x.CityCode);
        builder.HasIndex(x => x.AddressCity);

        builder.ComplexProperty(x => x.Coordinates, c =>
        {
            c.Property(p => p.Latitude).HasColumnName("latitude");
            c.Property(p => p.Longitude).HasColumnName("longitude");
        });

        builder.HasOne(x => x.Phones).WithOne(p => p.Office)
               .HasForeignKey<Phone>(p => p.OfficeId).OnDelete(DeleteBehavior.Cascade);
    }
}
