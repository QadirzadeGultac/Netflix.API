using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class WatchHistoryConfiguration:IEntityTypeConfiguration<WatchHistory>
    {
        public void Configure(EntityTypeBuilder<WatchHistory> builder)
        {
            //Table
            builder.ToTable("WatchHistory");

            //Primary Key
            builder.HasKey(h => h.Id);

            //Properties
            builder.Property(h => h.ProfileId).IsRequired();
            builder.Property(h => h.ContentId).IsRequired();
            builder.Property(h => h.EpisodeId).IsRequired(false);
            builder.Property(h => h.WatchedDurationSeconds).IsRequired();
            builder.Property(h => h.IsCompleted).IsRequired();
            builder.Property(h => h.LastWatchedAt).IsRequired();

            //Foreign Key
            builder.HasOne(p => p.Profiles).WithMany(u => u.WatchHistory)
                .HasForeignKey(p => p.ProfileId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Contents).WithMany(u => u.WatchHistory)
                .HasForeignKey(p => p.ContentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Episode).WithMany(u => u.WatchHistories)
                .HasForeignKey(p => p.EpisodeId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
