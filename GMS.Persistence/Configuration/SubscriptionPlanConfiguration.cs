using GMS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GMS.Persistence.Configuration
{
    public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlans>
    {
        public void Configure(EntityTypeBuilder<SubscriptionPlans> builder)
        {
            builder.ToTable("SubscriptionPlans");

            builder.HasKey(sp => sp.PlanId);

            builder.Property(sp => sp.PlanName)
                   .HasMaxLength(100);

            builder.Property(sp => sp.Amount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(sp => sp.IsActive)
                   .HasDefaultValue(true);
        }
    }
}