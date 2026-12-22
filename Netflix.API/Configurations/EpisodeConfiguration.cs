using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class EpisodeConfiguration:IEntityTypeConfiguration<Episode>
    {
        public void Configure(EntityTypeBuilder<Episode> builder)
        {
            //Table
            builder.ToTable("Episode");

            //Primary Key
            builder.HasKey(e => e.Id);

            //Properties
            builder.Property(e => e.ContentId).IsRequired();
            builder.Property(e => e.SeasonNumber).IsRequired();
            builder.Property(e => e.EpisodeNumber).IsRequired();
            builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            builder.Property(e => e.DurationMinutes).IsRequired();
            builder.Property(e => e.VideoUrl).IsRequired().HasMaxLength(500);
            builder.Property(e => e.ThumbnailUrl).IsRequired().HasMaxLength(500);
            builder.Property(e => e.ReleaseDate).IsRequired();

            //Foreign Key
            builder.HasOne(p => p.Content).WithMany(c => c.Episode)
            .HasForeignKey(p => p.ContentId).OnDelete(DeleteBehavior.Restrict);


            builder.HasIndex(e => new
            {
                e.ContentId,
                e.SeasonNumber,
                e.EpisodeNumber
            }).IsUnique();
        }
    }
}
