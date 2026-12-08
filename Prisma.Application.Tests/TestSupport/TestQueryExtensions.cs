using System.Collections;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace Prisma.Application.Tests.TestSupport;

/// <summary>
/// Runs EF Core async operators (FirstOrDefaultAsync, ToListAsync, ...) against an in-memory collection.
/// </summary>
internal static class TestQueryExtensions
{
    internal static IQueryable<T> AsAsyncQueryable<T>(this IEnumerable<T> source) =>
        new TestAsyncQueryable<T>(source);
}

internal sealed class TestAsyncQueryable<T>(IEnumerable<T> source)
    : IQueryable<T>,
        IAsyncEnumerable<T>
{
    private readonly IQueryable<T> _inner = source.AsQueryable();

    public Type ElementType => typeof(T);

    public Expression Expression => _inner.Expression;

    public IQueryProvider Provider => new TestAsyncQueryProvider(_inner.Provider);

    public IEnumerator<T> GetEnumerator() => _inner.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
        new TestAsyncEnumerator<T>(_inner.GetEnumerator());
}

internal sealed class TestAsyncEnumerator<T>(IEnumerator<T> inner) : IAsyncEnumerator<T>
{
    public T Current => inner.Current;

    public ValueTask DisposeAsync()
    {
        inner.Dispose();
        return ValueTask.CompletedTask;
    }

    public ValueTask<bool> MoveNextAsync() => ValueTask.FromResult(inner.MoveNext());
}

internal sealed class TestAsyncQueryProvider(IQueryProvider inner) : IAsyncQueryProvider
{
    public IQueryable CreateQuery(Expression expression) =>
        new TestAsyncQueryable<object>(inner.CreateQuery<object>(expression));

    public IQueryable<TElement> CreateQuery<TElement>(Expression expression) =>
        new TestAsyncQueryable<TElement>(inner.CreateQuery<TElement>(expression));

    public object Execute(Expression expression) => inner.Execute(expression);

    public TResult Execute<TResult>(Expression expression) => inner.Execute<TResult>(expression);

    public TResult ExecuteAsync<TResult>(
        Expression expression,
        CancellationToken cancellationToken = default
    )
    {
        var resultType = typeof(TResult).GetGenericArguments()[0];

        var result = typeof(IQueryProvider)
            .GetMethods()
            .First(method =>
                method.Name == nameof(IQueryProvider.Execute) && method.IsGenericMethod
            )
            .MakeGenericMethod(resultType)
            .Invoke(inner, [expression]);

        return (TResult)
            typeof(Task)
                .GetMethod(nameof(Task.FromResult))!
                .MakeGenericMethod(resultType)
                .Invoke(null, [result])!;
    }
}
