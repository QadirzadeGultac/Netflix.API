using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Netflix.API.Models;

namespace Netflix.API.Configurations
{
    public class PaymentConfiguration :IEntityTypeConfiguration<Payments>
    {
        public void Configure(EntityTypeBuilder<Payments> builder)
        {
            //Table
            builder.ToTable("Payments");

            //PrimaryKey
            builder.HasKey(p => p.Id);

            //Properties
            builder.Property(p => p.UserSubscriptionId).IsRequired();
            builder.Property(p => p.CardDataId).IsRequired();
            builder.Property(p => p.Amount).IsRequired();
            builder.Property(p => p.Currency).IsRequired().HasMaxLength(3); ;
            builder.Property(p => p.Status).IsRequired().HasMaxLength(20);
            builder.Property(p => p.ProviderTransactionId).IsRequired().HasMaxLength(256); ;
            builder.Property(p => p.PaidAt).IsRequired(false);

            //Foreign Key
            builder.HasOne(p => p.UserSubscription).WithMany(u => u.Payments)
                .HasForeignKey(p => p.UserSubscriptionId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.CardData).WithMany(u => u.Payments)
                .HasForeignKey(p => p.CardDataId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
