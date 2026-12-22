using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlans>
    {
        public void Configure(EntityTypeBuilder<SubscriptionPlans> builder)
        {
            //Table
            builder.ToTable("SubscriptionPlans");

            //Primary Key
            builder.HasKey(p => p.Id);

            //Properties
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Price).IsRequired().HasPrecision(10, 2);
            builder.Property(p => p.BillingCycle).IsRequired().HasMaxLength(30);
            builder.Property(p => p.MaxProfiles).IsRequired();
            builder.Property(p => p.MaxStreams).IsRequired();
            builder.Property(p => p.MaxQuality).IsRequired().HasMaxLength(30);
            builder.Property(p => p.IsActive).IsRequired();
        }
    }
}
