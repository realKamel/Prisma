using Ardalis.Specification;
using Prisma.Domain.Entities.UserAggregate;

namespace Prisma.Domain.Specifications.Registration;

/// <param name="email">Normalised (lower-case) email, as produced by EmailAddress.Create.</param>
public sealed class PendingRegistrationByEmailSpec
    : Specification<PendingRegistration>,
        ISingleResultSpecification<PendingRegistration>
{
    public PendingRegistrationByEmailSpec(string email)
    {
        Query.Where(p => p.Email == email);
    }
}

public sealed class ExpiredPendingRegistrationsSpec : Specification<PendingRegistration>
{
    public ExpiredPendingRegistrationsSpec(DateTimeOffset cutoff, int batchSize = 20)
    {
        Query.Where(p => p.UpdatedAt < cutoff).OrderBy(p => p.UpdatedAt).Take(batchSize);
    }
}