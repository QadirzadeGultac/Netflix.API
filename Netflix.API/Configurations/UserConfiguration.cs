using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<Users>
    {
        public void Configure(EntityTypeBuilder<Users> builder)
        {
            //Table
            builder.ToTable("Users");

            //Primary Key
            builder.HasKey(u => u.Id);

            //Properties
            builder.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
            builder.Property(u => u.Role).IsRequired().HasMaxLength(20).HasDefaultValue("User");
            builder.Property(u => u.DateOfBirth).IsRequired(false);
            builder.Property(u => u.IsActive).IsRequired();
            builder.Property(u => u.CreatedAt).IsRequired();
            builder.Property(u => u.UpdatedAt).IsRequired();

            //Unique Email
            // Only one Admin
            builder.HasIndex(u => u.Role).IsUnique().HasFilter("\"Role\" = 'Admin'");
            builder.HasIndex(u => u.Email).IsUnique();
        }
    }
}
