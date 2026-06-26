using GMS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GMS.Persistence.Configuration
{
    public class MemberConfiguration : IEntityTypeConfiguration<Members>
    {
        public void Configure(EntityTypeBuilder<Members> builder)
        {
            builder.ToTable("Members");

            builder.HasKey(m => m.MemberId);

            builder.Property(m => m.MemberCode)
                   .HasMaxLength(50);

            builder.Property(m => m.FullName)
                   .HasMaxLength(150);

            builder.Property(m => m.Mobile)
                   .HasMaxLength(15);

            builder.Property(m => m.Gender)
                   .HasMaxLength(10);

            builder.Property(m => m.Address)
                   .HasMaxLength(300);

            builder.Property(m => m.Height)
                   .HasMaxLength(10);

            builder.Property(m => m.Weight)
                   .HasMaxLength(10);

            builder.Property(m => m.Status)
                   .HasMaxLength(30);

            builder.Property(m => m.IsActive)
                   .HasDefaultValue(true);
        }
    }
}