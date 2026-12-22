using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class GenreConfiguration:IEntityTypeConfiguration<Genres>
    {
        public void Configure(EntityTypeBuilder<Genres> builder)
        {
            //Table
            builder.ToTable("Genres");

            //Primary Key
            builder.HasKey(g => g.Id);

            //Properties
            builder.Property(g => g.Genre).IsRequired().HasMaxLength(50);

            // Unique Index
            builder.HasIndex(g => g.Genre).IsUnique();
        }
    }
}
