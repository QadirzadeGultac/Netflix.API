using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class CardDataConfiguration : IEntityTypeConfiguration<CardData>
    {
        public void Configure(EntityTypeBuilder<CardData> builder)
        {
            //Table
            builder.ToTable("CardData");

            //Primary Key
            builder.HasKey(u => u.Id);

            //Properties
            builder.Property(u => u.UserId).IsRequired();
            builder.Property(u => u.CardToken).IsRequired().HasMaxLength(256);
            builder.Property(u => u.LastFourDigits).IsRequired().HasMaxLength(4);
            builder.Property(u => u.CardBrand).IsRequired().HasMaxLength(50);
            builder.Property(u => u.ExpMonth).IsRequired();
            builder.Property(u => u.ExpYear).IsRequired();
            builder.Property(u => u.IsDefault).IsRequired();
            builder.Property(u => u.CreatedAt).IsRequired();

            //Foreign Key
            builder.HasOne(p => p.User).WithMany(u => u.CardData)
                .HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
