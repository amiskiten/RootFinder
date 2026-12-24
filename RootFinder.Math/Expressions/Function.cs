namespace RootFinder.Math.Expressions;


internal sealed class Function : Expression
{
    public FunctionKind Kind { get; }
    public Expression Argument { get; }
    private Function(FunctionKind kind, Expression arg) { Kind = kind; Argument = arg; }

    public static Expression Create(FunctionKind kind, Expression arg)
    {
        if (arg is Constant c)
        {
            double v = Eval(kind, c.Value);
            if (double.IsFinite(v)) return new Constant(v);
        }
        return new Function(kind, arg);
    }

    private static double Eval(FunctionKind k, double v) => k switch
    {
        FunctionKind.Sin => System.Math.Sin(v),
        FunctionKind.Cos => System.Math.Cos(v),
        FunctionKind.Tan => System.Math.Tan(v),
        FunctionKind.Cot => System.Math.Cos(v) / System.Math.Sin(v),
        FunctionKind.Asin => System.Math.Asin(v),
        FunctionKind.Acos => System.Math.Acos(v),
        FunctionKind.Atan => System.Math.Atan(v),
        FunctionKind.Acot => (System.Math.PI / 2) - System.Math.Atan(v),   // arcctg ∈ (0; π)
        FunctionKind.Exp => System.Math.Exp(v),
        FunctionKind.Ln => System.Math.Log(v),
        FunctionKind.Sqrt => System.Math.Sqrt(v),
        FunctionKind.Abs => System.Math.Abs(v),
        _ => throw new ArgumentOutOfRangeException(nameof(k)),
    };

    public override double Evaluate(double x) => Eval(Kind, Argument.Evaluate(x));

    private static Expression InvSqrt1MinusU2(Expression u)
        => Power.Create(Sum.Create(1.0, Product.Create(-1.0, Power.Create(u, 2.0))), -0.5);

    private static Expression Inv1PlusU2(Expression u)
        => Power.Create(Sum.Create(1.0, Power.Create(u, 2.0)), -1.0);

    // Chain rule: (f(u))' = f'(u)·u'
    public override Expression Derivate()
    {
        Expression u = Argument;
        Expression inner = Kind switch
        {
            FunctionKind.Sin => Create(FunctionKind.Cos, u),
            FunctionKind.Cos => Product.Create(-1.0, Create(FunctionKind.Sin, u)),
            FunctionKind.Tan => Power.Create(Create(FunctionKind.Cos, u), -2.0),
            FunctionKind.Cot => Product.Create(-1.0, Power.Create(Create(FunctionKind.Sin, u), -2.0)),
            FunctionKind.Asin => InvSqrt1MinusU2(u),
            FunctionKind.Acos => Product.Create(-1.0, InvSqrt1MinusU2(u)),
            FunctionKind.Atan => Inv1PlusU2(u),
            FunctionKind.Acot => Product.Create(-1.0, Inv1PlusU2(u)),
            FunctionKind.Exp => this,
            FunctionKind.Ln => Power.Create(u, -1.0),
            FunctionKind.Sqrt => Product.Create(0.5, Power.Create(u, -0.5)),
            // u/|u| = sign(u) 
            FunctionKind.Abs => Product.Create(u, Power.Create(Create(FunctionKind.Abs, u), -1.0)),
            _ => throw new ArgumentOutOfRangeException(),
        };
        return Product.Create(inner, u.Derivate());
    }

    private static string NameOf(FunctionKind k) => k switch
    {
        FunctionKind.Sin => "sin",
        FunctionKind.Cos => "cos",
        FunctionKind.Tan => "tg",
        FunctionKind.Cot => "ctg",
        FunctionKind.Asin => "arcsin",
        FunctionKind.Acos => "arccos",
        FunctionKind.Atan => "arctg",
        FunctionKind.Acot => "arcctg",
        FunctionKind.Exp => "exp",
        FunctionKind.Ln => "ln",
        FunctionKind.Sqrt => "sqrt",
        _ => k.ToString().ToLowerInvariant(),
    };

    public override string ToDisplayString()
        => Kind == FunctionKind.Abs ? $"|{Argument}|" : $"{NameOf(Kind)}({Argument})";

    public override bool Equals(object? obj)
        => obj is Function f && Kind == f.Kind && Argument.Equals(f.Argument);
    public override int GetHashCode() => HashCode.Combine("fn", Kind, Argument);
}