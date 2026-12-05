using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Encryption;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Domain.Common;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Infrastructure.Persistence.Configurations;

namespace Prisma.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, ISecretCipher secretCipher)
    : IdentityDbContext<
        User,
        Role,
        Guid,
        IdentityUserClaim<Guid>,
        UserRole,
        IdentityUserLogin<Guid>,
        IdentityRoleClaim<Guid>,
        IdentityUserToken<Guid>
    >(options),
        IDataProtectionKeyContext,
        IReadonlyAppDbContext
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        base.OnModelCreating(builder);

        builder.Ignore<BaseDomainEvent>();

        builder.HasPostgresExtension("vector");

        // to apply all configuration for class that implements IEntityTypeConfiguration
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        //this is un avoidable because the config needs the services during construction
        builder.ApplyConfiguration(new VideoLibraryConfiguration(secretCipher));
    }

    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    public IQueryable<TEntity> Entity<TEntity, TKey>()
        where TEntity : class, IEntity<TKey>
        where TKey : struct
    {
        return Set<TEntity>().AsNoTracking();
    }
}
