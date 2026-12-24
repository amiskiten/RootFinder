using System.Globalization;

namespace RootFinder.Math.Expressions;

internal sealed class Constant(double value) : Expression
{
    public double Value { get; } = value;

    public override double Evaluate(double x) => Value;
    public override Expression Derivate() => new Constant(0);
    public override string ToDisplayString() => Value.ToString("G15", CultureInfo.InvariantCulture);
    public override bool Equals(object? obj) => obj is Constant c && c.Value.Equals(Value);
    public override int GetHashCode() => HashCode.Combine("const", Value);
}