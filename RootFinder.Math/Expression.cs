using RootFinder.Math.Expressions;

namespace RootFinder.Math;

public abstract class Expression
{
    public abstract double Evaluate(double x);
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
    public static Expression Const(double value) => new Constant(value);
    /// <summary>Logarithm</summary>
    /// <param name="b">base</param>
    /// <param name="a">indicator</param>
    public static Expression Log(Expression b, Expression a)
    {
        if (b is Constant bc)
        {
            if (!double.IsFinite(bc.Value) || bc.Value <= 0 || bc.Value == 1)
                throw new ArgumentException("Logarithm base is > 0 and ≠ 1.");

            return Product.Create(1 / System.Math.Log(bc.Value), Ln(a));
        }

        return Product.Create(Ln(a), Pow(Ln(b), -1.0));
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
    public static Expression operator +(Expression a, Expression b) => Sum.Create(a, b);
    public static Expression operator -(Expression a, Expression b) => a + (-1.0 * b);
    public static Expression operator -(Expression a) => -1.0 * a;
    public static Expression operator *(Expression a, Expression b) => Product.Create(a, b);
    public static Expression operator /(Expression a, Expression b) => a * Pow(b, -1.0);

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