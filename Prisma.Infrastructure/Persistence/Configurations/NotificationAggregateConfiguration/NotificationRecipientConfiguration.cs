using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prisma.Domain.Aggregates.NotificationAggregate;

namespace Prisma.Infrastructure.Persistence.Configurations.NotificationAggregateConfiguration;

internal sealed class NotificationRecipientConfiguration
    : IEntityTypeConfiguration<NotificationRecipient>
{
    public void Configure(EntityTypeBuilder<NotificationRecipient> builder)
    {
        builder.ToTable("NotificationRecipients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();

        builder
            .HasOne(x => x.Notification)
            .WithMany(x => x.Recipients)
            .HasForeignKey(x => x.NotificationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Recipient inbox: newest first, with unread filtering.
        builder
            .HasIndex(x => new
            {
                x.RecipientId,
                x.ReadAt,
                x.NotificationId,
            })
            .IsDescending(false, false, true)
            .HasFilter("\"IsDeleted\" = false");

        // Prevent duplicate delivery records.
        builder
            .HasIndex(x => new { x.NotificationId, x.RecipientId })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
