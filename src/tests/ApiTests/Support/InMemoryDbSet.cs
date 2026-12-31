using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;

namespace NttBankApi.ApiTests.Support;

// DbSet sobre uma lista em memória, com o provider assíncrono que CountAsync e ToListAsync exigem
public static class InMemoryDbSet
{
    public static DbSet<T> Create<T>(IEnumerable<T> source)
        where T : class
    {
        AsyncQueryable<T> query = new(source);
        Mock<DbSet<T>> set = new();

        set.As<IQueryable<T>>().Setup(item => item.Provider)
            .Returns(((IQueryable<T>)query).Provider);
        set.As<IQueryable<T>>().Setup(item => item.Expression)
            .Returns(((IQueryable<T>)query).Expression);
        set.As<IQueryable<T>>().Setup(item => item.ElementType)
            .Returns(typeof(T));

        return set.Object;
    }

    private sealed class AsyncQueryable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public AsyncQueryable(IEnumerable<T> source)
            : base(source)
        {
        }

        public AsyncQueryable(Expression expression)
            : base(expression)
        {
        }

        IQueryProvider IQueryable.Provider
        {
            get
            {
                return new AsyncProvider<T>(this);
            }
        }

        public async IAsyncEnumerator<T> GetAsyncEnumerator(
            CancellationToken cancellationToken = default)
        {
            foreach (T item in this.AsEnumerable())
            {
                yield return item;
            }

            await Task.CompletedTask;
        }
    }

    private sealed class AsyncProvider<TEntity>(IQueryProvider inner) : IAsyncQueryProvider
    {
        public IQueryable CreateQuery(Expression expression)
        {
            return new AsyncQueryable<TEntity>(expression);
        }

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            return new AsyncQueryable<TElement>(expression);
        }

        public object? Execute(Expression expression)
        {
            return inner.Execute(expression);
        }

        public TResult Execute<TResult>(Expression expression)
        {
            return inner.Execute<TResult>(expression);
        }

        // só cobre CountAsync, a única execução assíncrona que passa por aqui
        public TResult ExecuteAsync<TResult>(
            Expression expression,
            CancellationToken cancellationToken = default)
        {
            return (TResult)(object)Task.FromResult(inner.Execute<int>(expression));
        }
    }
}
