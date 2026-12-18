using Ardalis.SmartEnum;

namespace Prisma.Domain.Aggregates.FileObjectAggregate;

public sealed class FileStatus : SmartEnum<FileStatus>
{
    public static readonly FileStatus PendingUpload = new(nameof(PendingUpload), 1);

    public static readonly FileStatus PendingScan = new(nameof(PendingScan), 2);

    public static readonly FileStatus Scanning = new(nameof(Scanning), 3);

    public static readonly FileStatus Available = new(nameof(Available), 4);

    public static readonly FileStatus Rejected = new(nameof(Rejected), 5);

    public static readonly FileStatus ScanFailed = new(nameof(ScanFailed), 6);

    public bool CanBeDownloaded => this == Available;

    public bool CanStartScanning => this == PendingScan || this == ScanFailed;

    public bool IsTerminal => this == Available || this == Rejected;

    private FileStatus(string name, int value)
        : base(name, value) { }

    public bool CanTransitionTo(FileStatus target)
    {
        switch (this)
        {
            case var current when current == PendingUpload:
                return target == PendingScan || target == Available;

            case var current when current == PendingScan:
                return target == Scanning;

            case var current when current == Scanning:
                return target == Available || target == Rejected || target == ScanFailed;

            case var current when current == ScanFailed:
                return target == PendingScan;

            default:
                return false;
        }
    }
}
