using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class FavoriteConfiguration: IEntityTypeConfiguration<Favorite>
    {
        public void Configure(EntityTypeBuilder<Favorite> builder)
        {
            builder.ToTable("Favorite");
            builder.HasKey(x => x.Id);

            //Properties
            builder.Property(x => x.Id).IsRequired();
            builder.Property(c => c.ProfileId).IsRequired();
            builder.Property(c => c.ContentId).IsRequired();
            builder.Property(c => c.CreatedAt).IsRequired();

            builder.HasOne(p => p.Profile).WithMany(u => u.Favorite)
                .HasForeignKey(p => p.ProfileId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Content).WithMany(u => u.Favorite)
                .HasForeignKey(p => p.ContentId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.ProfileId, x.ContentId })
                .IsUnique();
        }
    }
}
