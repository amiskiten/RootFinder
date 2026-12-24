using RootFinder.Math.Expressions;

namespace RootFinder.Math;

public sealed class Equation(Expression left, Expression right)
{
    public Expression Left { get; } = left;
    public Expression Right { get; } = right;
    public Expression F { get; } = Sum.Create(left, Product.Create(-1.0, right));

    private Expression? _fPrime;
    public Expression FPrime => _fPrime ??= F.Derivate();

    public Equation(Expression f) : this(f, new Constant(0)) { }

    public override string ToString() => $"{Left} = {Right}";
}