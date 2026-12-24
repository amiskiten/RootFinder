namespace RootFinder.Math;

public abstract class Expression
{
    public abstract double Evaluate(double x);

    public abstract Expression Derivate();

    public abstract string ToDisplayString();

    public static Expression operator +(Expression left, Expression right)
    {
        if (left is SummExpression summL)
        {
            summL.Add(right);
            return summL;
        }
        else if (right is SummExpression summR)
        {
            summR.Add(left);
        }
        return new SummExpression([left, right]);
    }
}
