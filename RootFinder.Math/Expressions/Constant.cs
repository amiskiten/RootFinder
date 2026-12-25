using System.Globalization;
using System.Numerics;

namespace RootFinder.Math.Expressions;

internal sealed class Constant(Complex value) : Expression
{
    public Complex Value { get; } = value;

    public override Complex Evaluate(Complex x) => Value;
    public override Expression Derivate() => new Constant(0);
    public override string ToDisplayString() => ComplexFormat.Format(Value);
    public override bool Equals(object? obj) => obj is Constant c && c.Value.Equals(Value);
    public override int GetHashCode() => HashCode.Combine("const", Value);
}