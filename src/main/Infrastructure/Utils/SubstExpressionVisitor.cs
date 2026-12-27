using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace NttBankApi.Infrastructure.Utils;

[ExcludeFromCodeCoverage]
public sealed class SubstExpressionVisitor : ExpressionVisitor
{
    public Dictionary<Expression, Expression> Subst { get; } = [];

    protected override Expression VisitParameter(
        ParameterExpression node)
    {
        return Subst.GetValueOrDefault(node, node);
    }
}
