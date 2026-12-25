using System.Numerics;

namespace RootFinder.Math;


public enum SolveStatus
{
    Converged,
    IterationLimit,
    NoSignChange,
    Diverged,
    InvalidInput
}

public class IterationStep
{
    public int Index { get; init; }
    public Complex X { get; init; }
    public Complex Fx { get; init; }
    public double Error { get; init; }       //x_{n} - x_{n-1}| or |f(x_n)|
}

public class SolveResult
{
    public SolveStatus Status { get; init; }
    public Complex? Root { get; init; }      // null if diverged
    public int Iterations { get; init; }
    public TimeSpan Elapsed { get; init; }
    public List<IterationStep> History { get; init; } = [];
}