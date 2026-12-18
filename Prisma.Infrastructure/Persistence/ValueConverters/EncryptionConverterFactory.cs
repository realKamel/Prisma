using Prisma.Application.Abstractions.Encryption;

namespace Prisma.Infrastructure.Persistence.ValueConverters;

public static class EncryptionConverterFactory
{
    public static EncryptionConverter Create(ISecretCipher cipher) =>
        new(
            value => value == null ? null : cipher.Encrypt(value),
            value => value == null ? null : cipher.Decrypt(value)
        );
}
