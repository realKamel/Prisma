using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Prisma.Infrastructure.Persistence.ValueConverters;

public sealed class EncryptionConverter(
    Expression<Func<string?, string?>> convertToProviderExpression,
    Expression<Func<string?, string?>> convertFromProviderExpression,
    ConverterMappingHints? mappingHints = null
)
    : ValueConverter<string?, string?>(
        convertToProviderExpression,
        convertFromProviderExpression,
        mappingHints
    );
