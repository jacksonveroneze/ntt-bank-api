using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace NttBankApi.Infrastructure.Utils;

[ExcludeFromCodeCoverage]
public static class PredicateExtensions
{
    extension<TType>(Expression<Func<TType, bool>> left)
    {
        public Expression<Func<TType, bool>> And(
            Expression<Func<TType, bool>> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);

            ParameterExpression parameter = left.Parameters[0];

            SubstExpressionVisitor visitor =
                new() { Subst = { [right.Parameters[0]] = parameter } };

            BinaryExpression body = Expression
                .AndAlso(left.Body, visitor.Visit(right.Body));

            return Expression
                .Lambda<Func<TType, bool>>(body, parameter);
        }

        public Expression<Func<TType, bool>> Or(
            Expression<Func<TType, bool>> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);

            ParameterExpression parameter = left.Parameters[0];

            SubstExpressionVisitor visitor =
                new() { Subst = { [right.Parameters[0]] = parameter } };

            BinaryExpression body = Expression
                .Or(left.Body, visitor.Visit(right.Body));

            return Expression
                .Lambda<Func<TType, bool>>(body, parameter);
        }
    }
}
