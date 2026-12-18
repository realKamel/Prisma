namespace Prisma.Application.Common.DTOs;

public sealed record CursorPagedList<T, TCursor>
{
    public IReadOnlyCollection<T> Items { get; init; }

    public TCursor? NextCursor { get; init; }

    public bool HasMore => NextCursor is not null;

    public CursorPagedList(IReadOnlyCollection<T> items, TCursor? nextCursor)
    {
        Items = items.ToList().AsReadOnly();
        NextCursor = nextCursor;
    }

    private CursorPagedList()
    {
        Items = [];
    }
}
