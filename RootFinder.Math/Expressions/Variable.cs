using System.Numerics;

namespace RootFinder.Math.Expressions;

internal sealed class Variable : Expression
{
    public static readonly Variable Instance = new();
    private Variable() { }

    public override Complex Evaluate(Complex x, NumberDomain domain = NumberDomain.Complex)
    => domain == NumberDomain.Real && !IsRealValue(x) ? Undefined : x;
    public override Expression Derivate() => new Constant(1);
    public override string ToDisplayString() => "x";
    public override bool Equals(object? obj) => obj is Variable;
    public override int GetHashCode() => nameof(Variable).GetHashCode();
}