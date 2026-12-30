using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class ContentConfiguration: IEntityTypeConfiguration<Contents>
    {
        public void Configure(EntityTypeBuilder<Contents> builder)
        {
            //Table
            builder.ToTable("Contents");

            //Primary Key
            builder.HasKey(c => c.Id);

            //Properties
            builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Descriptions).IsRequired().HasMaxLength(2000); ;
            builder.Property(c => c.ContentType).IsRequired().HasMaxLength(20);
            builder.Property(c => c.ReleaseYear).IsRequired();
            builder.Property(c => c.DurationMinutes).IsRequired(false);
            builder.Property(c => c.AgeRating).IsRequired().HasMaxLength(10);
            builder.Property(c => c.Language).IsRequired().HasMaxLength(50);
            builder.Property(c => c.ThumbnailUrl).IsRequired().HasMaxLength(500);
            builder.Property(c => c.TrailerUrl).IsRequired(false).HasMaxLength(500);
            builder.Property(c => c.VideoUrl).IsRequired(false).HasMaxLength(500);
            builder.Property(c => c.Rating).IsRequired().HasPrecision(3, 1);
            builder.Property(c => c.CreatedAt).IsRequired();
        }
    }
}
