using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class UserSubscriptionConfiguration : IEntityTypeConfiguration<UserSubscriptions>
    {
        public void Configure(EntityTypeBuilder<UserSubscriptions> builder)
        {
            //Table
            builder.ToTable("UserSubscriptions");

            //Primary key
            builder.HasKey(s => s.Id);

            //Properties
            builder.Property(s => s.UserId).IsRequired();
            builder.Property(s => s.PlanId).IsRequired();
            builder.Property(s => s.CardDataId).IsRequired();
            builder.Property(s => s.Status).IsRequired().HasMaxLength(20);
            builder.Property(s => s.StartDate).IsRequired(false);
            builder.Property(s => s.EndDate).IsRequired(false);
            builder.Property(s => s.AutoRenew).IsRequired();
            builder.Property(s => s.CanceledAt).IsRequired(false);

            //Foreign Key
            builder.HasOne(p => p.User).WithMany(u => u.UserSubscriptions)
                .HasForeignKey(u => u.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Plan).WithMany(u => u.UserSubscriptions)
                .HasForeignKey(u => u.PlanId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.CardData).WithMany(u => u.UserSubscriptions)
                .HasForeignKey(u => u.CardDataId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
