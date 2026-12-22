using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class ContentGenresConfiguration:IEntityTypeConfiguration<ContentGenres>
    {
        public void Configure(EntityTypeBuilder<ContentGenres> builder)
        {
            //Table
            builder.ToTable("ContentGenres");
            
            //Primary Key
            builder.HasKey(x => x.Id);

            //Properties
            builder.Property(x => x.ContentId).IsRequired();
            builder.Property(x => x.GenreId).IsRequired();

            // Foreign Key
            builder.HasOne(p => p.Content).WithMany(x => x.ContentGenres)
                .HasForeignKey(p => p.ContentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Genre).WithMany(x => x.ContentGenres)
                .HasForeignKey(p => p.GenreId).OnDelete(DeleteBehavior.Restrict);

            // Unique Index
            builder.HasIndex(x => new
            {
                x.ContentId,
                x.GenreId
            }).IsUnique();
        }
    }
}
