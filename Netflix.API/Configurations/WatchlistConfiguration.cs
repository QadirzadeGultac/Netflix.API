using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class WatchlistConfiguration:IEntityTypeConfiguration<Watchlist>
    {
        public void Configure(EntityTypeBuilder<Watchlist> builder)
        {
            //Table
            builder.ToTable("Watchlist");

            //Primary Key
            builder.HasKey(l => l.Id);

            //Properties
            builder.Property(l => l.ProfileId).IsRequired();
            builder.Property(l => l.ContentId).IsRequired();
            builder.Property(l => l.AddedAt).IsRequired();

            //Foreign Key
            builder.HasOne(p => p.Profile).WithMany(u => u.Watchlist)
                .HasForeignKey(p => p.ProfileId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Content).WithMany(u => u.Watchlist)
                .HasForeignKey(p => p.ContentId).OnDelete(DeleteBehavior.Restrict);

            //Unique Index
            builder.HasIndex(l => new
            {
                l.ProfileId,
                l.ContentId
            }).IsUnique();
        }
    }
}
