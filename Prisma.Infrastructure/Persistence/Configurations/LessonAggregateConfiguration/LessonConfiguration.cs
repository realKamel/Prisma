using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Entities.QuizAggregate;
using Prisma.Infrastructure.Persistence.Configurations.ValueObjectConfigurations;

namespace Prisma.Infrastructure.Persistence.Configurations.LessonAggregateConfiguration;

internal sealed class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Price).HasPrecision(12, 2);

        builder.ComplexProperty(x => x.Money).ConfigureMoney<Lesson>();
        builder.ComplexProperty(x => x.ValidityRange).ConfigureDateRange<Lesson>();
        builder.ComplexProperty(x => x.TimeDuration).ConfigureTimeDuration<Lesson>("TimeDuration");
        builder
            .ComplexProperty(x => x.ValidityDuration)
            .ConfigureTimeDuration<Lesson>("ValidityDuration");

        builder.HasMany(l => l.RedeemCodes).WithOne(r => r.Lesson).HasForeignKey(r => r.LessonId);

        builder.HasOne(l => l.Quiz).WithOne(l => l.Lesson).HasForeignKey<Quiz>(q => q.LessonId);

        builder.HasOne(l => l.Teacher).WithMany(t => t.Lessons).HasForeignKey(l => l.TeacherId);

        builder
            .HasOne(l => l.Assignment)
            .WithOne(l => l.Lesson)
            .HasForeignKey<Assignment>(l => l.LessonId);

        builder
            .HasMany(x => x.LessonMaterials)
            .WithOne(x => x.Lesson)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(e => e.Chunks)
            .WithOne(e => e.Lesson)
            .HasForeignKey(e => e.LessonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.PublicId).IsUnique().HasFilter("\"IsDeleted\" = false");

        builder.Property<uint>("xmin").IsRowVersion();

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
