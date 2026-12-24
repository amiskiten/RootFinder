namespace RootFinder.Math;

public class Constant() : Expression
{
    public double Value { get; }

    public override Expression Derivate() => new Constant();

    public override double Evaluate(double x)
    {
        throw new NotImplementedException();
    }

    public override bool StructuralEquals(Expression other)
        => other is Constant c && Math.Abs(c.Value - Value) < 1e-15;

    public override int StructuralHashCode()
        => Value.GetHashCode();

    public override string ToDisplayString()
    {
        throw new NotImplementedException();
    }
}

