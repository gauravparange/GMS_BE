using GMS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace GymManagement.Persistence.Configuration
{
    public class MemberSubscriptionConfiguration : IEntityTypeConfiguration<MemberSubscription>
    {
        public void Configure(EntityTypeBuilder<MemberSubscription> builder)
        {
            builder.ToTable("MemberSubscriptions");

            builder.HasKey(ms => ms.MemberSubscriptionId);

            builder.Property(ms => ms.Amount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(ms => ms.Status)
                   .HasMaxLength(50);

            builder.HasOne<Members>()
                   .WithMany()
                   .HasForeignKey(ms => ms.MemberId);

            builder.HasOne<SubscriptionPlans>()
                   .WithMany()
                   .HasForeignKey(ms => ms.PlanId);
        }
    }
}
