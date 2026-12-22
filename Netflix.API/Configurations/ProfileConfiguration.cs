using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class ProfileConfiguration : IEntityTypeConfiguration<Profiles>
    {
        public void Configure(EntityTypeBuilder<Profiles> builder)
        {
            //Table
            builder.ToTable("Profiles");

            //Primary Key
            builder.HasKey(u => u.Id);

            //Properties
            builder.Property(u => u.UserId).IsRequired();
            builder.Property(u => u.Name).IsRequired().HasMaxLength(50);
            builder.Property(u => u.IsKids).IsRequired();
            builder.Property(u => u.AvatarUrl).IsRequired().HasMaxLength(500);
            builder.Property(u => u.PinCode).IsRequired().HasMaxLength(4);
            builder.Property(u => u.CreatedAt).IsRequired();

            //Foreign Key
            builder.HasOne(p => p.User).WithMany(u => u.Profiles)
    .HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
