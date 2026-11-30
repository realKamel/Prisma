using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prisma.Domain.Aggregates.NotificationAggregate;

namespace Prisma.Infrastructure.Persistence.Configurations;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();

        // Cursor pagination and unread aggregation both filter by conversation,
        // then walk  newest-first.
        builder
            .HasIndex(x => new
            {
                x.UserId,
                x.CreatedAt,
                x.Id,
            })
            .IsDescending(false, true, true);

        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(100).IsRequired();

        builder
            .HasIndex(x => new
            {
                x.WorkspaceId,
                x.CreatedAt,
                x.Id,
            })
            .IsDescending(false, true, true);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
