using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prisma.Domain.Aggregates.ChatAggregate;

namespace Prisma.Infrastructure.Persistence.Configurations.ConversationAggregateConfiguration;

internal sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Content).HasMaxLength(Conversation.MaxMessageLength).IsRequired();

        // Cursor pagination and unread aggregation both filter by conversation,
        // then walk messages newest-first.
        builder.HasIndex(x => new { x.ConversationId, x.SentAt }).IsDescending(false, true);

        builder.Property(x => x.ClientMessageId);

        // Backstop for the aggregate-level dedupe: a retried send must never insert twice.
        // Rows written before the column existed keep it null and stay outside the index.
        builder
            .HasIndex(x => new { x.ConversationId, x.ClientMessageId })
            .IsUnique()
            .HasFilter("\"ClientMessageId\" IS NOT NULL");
    }
}
