using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prisma.Domain.Entities.UserAggregate;

namespace Prisma.Infrastructure.Persistence.Configurations;

// ASSUMPTION: configurations are picked up with ApplyConfigurationsFromAssembly (as UserConfiguration is).
internal sealed class PendingRegistrationConfiguration : IEntityTypeConfiguration<PendingRegistration>
{
    public void Configure(EntityTypeBuilder<PendingRegistration> builder)
    {
        builder.ToTable("PendingRegistrations");

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.Property(x => x.Email).HasMaxLength(255).IsRequired();
        builder.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(x => x.ParentPhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.SecondName).HasMaxLength(50).IsRequired();
        builder.Property(x => x.ThirdName).HasMaxLength(50);
        builder.Property(x => x.LastName).HasMaxLength(50);
        builder.Property(x => x.PasswordHash).IsRequired();
        builder.Property(x => x.CodeHash).HasMaxLength(32);

        // One pending sign-up per email, same filtered-index style as EmailIndex on Users.
        builder
            .HasIndex(x => x.Email)
            .IsUnique()
            .HasDatabaseName("PendingRegistrationEmailIndex")
            .HasFilter("\"IsDeleted\" = false");

        // For the sweep that deletes old rows.
        builder.HasIndex(x => x.UpdatedAt).HasDatabaseName("PendingRegistrationUpdatedAtIndex");
    }
}