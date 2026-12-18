using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prisma.Domain.Aggregates.NotificationAggregate;

namespace Prisma.Infrastructure.Persistence.Configurations.NotificationAggregateConfiguration;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(100).IsRequired();

        builder.Property(x => x.Title).HasMaxLength(Notification.MaxTitleLength).IsRequired();

        builder.Property(x => x.Message).HasMaxLength(Notification.MaxMessageLength).IsRequired();

        builder.Property(x => x.Data).HasMaxLength(Notification.MaxDataLength);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
