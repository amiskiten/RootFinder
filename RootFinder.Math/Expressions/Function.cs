using System.Numerics;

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
            Complex v = Eval(kind, c.Value);
            if (Complex.IsFinite(v)) return new Constant(v);
        }
        return new Function(kind, arg);
    }

    private static Complex Eval(FunctionKind k, Complex v) => k switch
    {
        FunctionKind.Sin => Complex.Sin(v),
        FunctionKind.Cos => Complex.Cos(v),
        FunctionKind.Tan => Complex.Tan(v),
        FunctionKind.Cot => Complex.Cos(v) / Complex.Sin(v),
        FunctionKind.Asin => Complex.Asin(v),
        FunctionKind.Acos => Complex.Acos(v),
        FunctionKind.Atan => Complex.Atan(v),
        FunctionKind.Acot => (System.Math.PI / 2) - Complex.Atan(v),
        FunctionKind.Exp => Complex.Exp(v),
        FunctionKind.Ln => Complex.Log(v),
        FunctionKind.Sqrt => Complex.Sqrt(v),
        FunctionKind.Abs => Complex.Abs(v),
        _ => throw new ArgumentOutOfRangeException(nameof(k)),
    };

    public override Complex Evaluate(Complex x, NumberDomain domain = NumberDomain.Complex)
    {
        Complex a = Argument.Evaluate(x, domain);
        if (domain == NumberDomain.Complex) return Eval(Kind, a);

        if (!IsRealValue(a)) return Undefined;
        double v = a.Real;
        return Kind switch
        {
            FunctionKind.Ln => v > 0 ? System.Math.Log(v) : Undefined,
            FunctionKind.Sqrt => v >= 0 ? System.Math.Sqrt(v) : Undefined,
            FunctionKind.Asin => System.Math.Abs(v) <= 1 ? System.Math.Asin(v) : Undefined,
            FunctionKind.Acos => System.Math.Abs(v) <= 1 ? System.Math.Acos(v) : Undefined,
            _ => Eval(Kind, a)   // sin/cos/tan/cot/exp/atan/acot/abs
        };
    }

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