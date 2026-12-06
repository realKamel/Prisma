using System.Globalization;

namespace Prisma.Infrastructure.Encryption.BunnyCdnTokenAuthentication;

internal static class TimeExtensions
{
    internal static string ToUnixTimestamp(this DateTimeOffset time) =>
        time.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
}
