using System.Numerics;

namespace RootFinder.Math.Expressions;

internal sealed class Power : Expression
{
    public Expression Base { get; }
    public Expression Exponent { get; }
    private Power(Expression b, Expression e) { Base = b; Exponent = e; }

    public static Expression Create(Expression b, Expression e)
    {
        if (e is Constant ec)
        {
            if (ec.Value == 0) return new Constant(1);  // x^0 → 1 (0^0 ≡ 1)
            if (ec.Value == 1) return b;
            if (b is Constant bc) return new Constant(Complex.Pow(bc.Value, ec.Value));
        }
        if (b is Constant b1 && b1.Value == 1) return new Constant(1);
        return new Power(b, e);
    }

    public override Complex Evaluate(Complex x, NumberDomain domain = NumberDomain.Complex)
    {
        Complex b = Base.Evaluate(x, domain), e = Exponent.Evaluate(x, domain);
        if (domain == NumberDomain.Complex) return Complex.Pow(b, e);

        if (!IsRealValue(b) || !IsRealValue(e)) return Undefined;
        double br = b.Real, er = e.Real;
        if (double.IsNaN(br) || double.IsNaN(er)) return Undefined;

        bool intExp = System.Math.Abs(er - System.Math.Round(er)) < 1e-12;
        if (br < 0 && !intExp) return Undefined;          // (-2)^0.5 not defined in R
        if (br == 0 && er <= 0) return er == 0 ? 1 : Undefined; // 0^0=1
        return System.Math.Pow(br, er);
    }

    public override Expression Derivate()
    {
        //(u^c)' = c·u^(c−1)·u'
        if (Exponent is Constant c)
            return Product.Create(c.Value, Create(Base, c.Value - 1), Base.Derivate());

        //(u^v)' = u^v · (v'·ln u + v·u'/u)
        var logPart = Product.Create(Exponent.Derivate(), Function.Create(FunctionKind.Ln, Base));
        var fracPart = Product.Create(Exponent, Base.Derivate(), Create(Base, -1.0));
        return Product.Create(this, Sum.Create(logPart, fracPart));
    }

    public override string ToDisplayString() => $"{Wrap(Base)}^{Wrap(Exponent)}";

    private static string Wrap(Expression e) => e switch
    {
        Variable or Function => e.ToDisplayString(),
        _ => $"({e})",
    };

    public override bool Equals(object? obj)
        => obj is Power p && Base.Equals(p.Base) && Exponent.Equals(p.Exponent);
    public override int GetHashCode() => HashCode.Combine("pow", Base, Exponent);
}