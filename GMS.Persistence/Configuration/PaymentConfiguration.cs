using GMS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GMS.Persistence.Configuration
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");

            builder.HasKey(p => p.PaymentId);

            builder.Property(p => p.Amount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.PaymentMode)
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Notes)
                   .HasMaxLength(500);

            builder.HasOne<MemberSubscription>()
                   .WithMany()
                   .HasForeignKey(p => p.SubscriptionId);
        }
    }
}