using GMS.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GMS.Persistence.Configuration
{
    public class UsersConfiguration : IEntityTypeConfiguration<Users>
    {
        public void Configure(EntityTypeBuilder<Users> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.UserId);

            builder.Property(u => u.Name)
                   .HasMaxLength(150);

            builder.Property(u => u.Mobile)
                   .HasMaxLength(15);

            builder.Property(u => u.Email)
                   .HasMaxLength(150);

            builder.Property(u => u.UserName)
                   .HasMaxLength(100);

            builder.Property(u => u.PasswordHash)
                   .HasMaxLength(500);

            builder.Property(u => u.PasswordSalt)
                   .HasMaxLength(500);

            builder.Property(u => u.IsActive)
                   .HasDefaultValue(true);

            builder.HasOne<Roles>()
                   .WithMany()
                   .HasForeignKey(u => u.RoleId);
        }
    }
}