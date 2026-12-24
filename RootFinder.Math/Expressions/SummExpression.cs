namespace RootFinder.Math;

internal class SummExpression(List<Expression> expressions) : Expression
{
    private readonly List<Expression> _exprs = expressions;

    public override Expression Derivate()
    {
        List<Expression> derivates = [];
        foreach (var expression in _exprs) derivates.Add(expression.Derivate());
        return new SummExpression(derivates);
    }

    public override double Evaluate(double x)
    {
        throw new NotImplementedException();
    }

    public override string ToDisplayString()
    {
        throw new NotImplementedException();
    }

    public void Add(Expression expr)
    {
        if (expr is SummExpression summ) _exprs.AddRange(summ._exprs);
        else _exprs.Add(expr);
    }
}
