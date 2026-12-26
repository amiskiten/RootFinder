using System.Numerics;
using RootFinder.Math.Expressions;

namespace RootFinder.Math;

public abstract class Expression
{
    public abstract Complex Evaluate(Complex x, NumberDomain domain = NumberDomain.Complex);

    public Complex EvaluateReal(double x) => Evaluate(new Complex(x, 0), NumberDomain.Real);
    public bool IsDefinedRealAt(double x)
    {
        var v = EvaluateReal(x);
        return !Complex.IsNaN(v) && IsRealValue(v);
    }

    protected static bool IsRealValue(Complex z) => System.Math.Abs(z.Imaginary) < 1e-9;
    protected static Complex Undefined => Complex.NaN;
    public abstract Expression Derivate();
    public abstract string ToDisplayString();
    public sealed override string ToString() => ToDisplayString();

    public abstract override bool Equals(object? obj);
    public abstract override int GetHashCode();

    public static Expression X => Variable.Instance;
    public static Expression Pow(Expression b, Expression e) => Power.Create(b, e);
    public static Expression Sin(Expression a) => Function.Create(FunctionKind.Sin, a);
    public static Expression Cos(Expression a) => Function.Create(FunctionKind.Cos, a);
    public static Expression Tan(Expression a) => Function.Create(FunctionKind.Tan, a);
    public static Expression Exp(Expression a) => Function.Create(FunctionKind.Exp, a);
    public static Expression Const(Complex value) => new Constant(value);
    /// <summary>Logarithm</summary>
    /// <param name="b">base</param>
    /// <param name="a">indicator</param>
    public static Expression Log(Expression b, Expression a)
    {
        if (b is Constant bc)
        {
            if (!Complex.IsFinite(bc.Value) || bc.Value == 0 || bc.Value == 1)
                throw new ArgumentException("Logarithm base must be finite, ≠ 0 and ≠ 1.");

            var logb = Complex.Log(bc.Value);
            if (logb == 0) throw new ArgumentException("Logarithm base ≠ 1.");
            return Product.Create(1 / logb, Ln(a));
        }
        return Product.Create(Ln(a), Pow(Ln(b), -Complex.One));
    }
    public static Expression Ln(Expression a) => Function.Create(FunctionKind.Ln, a);
    public static Expression Sqrt(Expression a) => Function.Create(FunctionKind.Sqrt, a);

    public static Expression Cot(Expression a) => Function.Create(FunctionKind.Cot, a);
    public static Expression Asin(Expression a) => Function.Create(FunctionKind.Asin, a);
    public static Expression Acos(Expression a) => Function.Create(FunctionKind.Acos, a);
    public static Expression Atan(Expression a) => Function.Create(FunctionKind.Atan, a);
    public static Expression Acot(Expression a) => Function.Create(FunctionKind.Acot, a);
    public static Expression Abs(Expression a) => Function.Create(FunctionKind.Abs, a);


    public static implicit operator Expression(double v) => new Constant(v);
    public static implicit operator Expression(Complex v) => new Constant(v);
    public static Expression operator +(Expression a, Expression b) => Sum.Create(a, b);
    public static Expression operator -(Expression a, Expression b) => a + (-1 * b);
    public static Expression operator -(Expression a) => -1 * a;
    public static Expression operator *(Expression a, Expression b) => Product.Create(a, b);
    public static Expression operator /(Expression a, Expression b) => a * Pow(b, -1);

    internal static bool MultisetEquals(Expression[] a, Expression[] b)
    {
        if (a.Length != b.Length) return false;
        var used = new bool[b.Length];
        foreach (var x in a)
        {
            bool found = false;
            for (int j = 0; j < b.Length; j++)
                if (!used[j] && x.Equals(b[j])) { used[j] = true; found = true; break; }
            if (!found) return false;
        }
        return true;
    }
}