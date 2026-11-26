using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prisma.Application.Abstractions.Encryption;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using Prisma.Infrastructure.Persistence.ValueConverters;

namespace Prisma.Infrastructure.Persistence.Configurations;

internal sealed class VideoLibraryConfiguration(ISecretCipher cipher)
    : IEntityTypeConfiguration<VideoLibrary>
{
    public void Configure(EntityTypeBuilder<VideoLibrary> builder)
    {
        var converter = EncryptionConverterFactory.Create(cipher);

        builder.HasKey(x => x.Id);

        // builder.HasIndex(x => x.ProviderLibraryId).IsUnique().HasFilter("\"IsDeleted\" = false");
        builder
            .HasIndex(x => x.ProviderLibraryId)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false AND \"ProviderLibraryId\" IS NOT NULL");

        builder
            .HasMany(x => x.Videos)
            .WithOne(y => y.VideoLibrary)
            .HasForeignKey(x => x.VideoLibraryId);

        // builder
        //     .HasOne<Teacher>(x => x.Teacher)
        //     .WithOne(x => x.VideoLibrary)
        //     .HasForeignKey<VideoLibrary>(x => x.TeacherId);
        //

        builder.HasIndex(x => x.TeacherId).IsUnique().HasFilter("\"IsDeleted\" = false");

        builder
            .Property(x => x.Status)
            .HasConversion(status => status.Value, value => VideoLibraryStatus.FromValue(value));

        builder.Property(x => x.LibraryApiKey).HasConversion(converter);
        builder.Property(x => x.ReadOnlyApiKey).HasConversion(converter);

        builder.Property<uint>("xmin").IsRowVersion();

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
