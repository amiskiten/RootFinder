namespace RootFinder.Math.Expressions;

internal sealed class Variable : Expression
{
    public static readonly Variable Instance = new();
    private Variable() { }

    public override double Evaluate(double x) => x;
    public override Expression Derivate() => new Constant(1);
    public override string ToDisplayString() => "x";
    public override bool Equals(object? obj) => obj is Variable;
    public override int GetHashCode() => nameof(Variable).GetHashCode();
}