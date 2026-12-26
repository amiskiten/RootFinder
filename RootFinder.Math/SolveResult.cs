using System.Numerics;

namespace RootFinder.Math;

public enum SolveStatus { Converged, IterationLimit, NoSignChange, Diverged, InvalidInput }

public class IterationStep
{
    public int Index { get; init; }
    public Complex X { get; init; }
    public Complex Fx { get; init; }
    public double Error { get; init; }
}

public class SolveResult
{
    public SolveStatus Status { get; init; }
    public Complex? Root { get; init; }
    public int Iterations { get; init; }
    public TimeSpan Elapsed { get; init; }
    public List<IterationStep> History { get; init; } = [];
    public string? Message { get; init; }

    public static SolveResult Success(Complex root, List<IterationStep> h, TimeSpan t)
        => new() { Status = SolveStatus.Converged, Root = root, Iterations = h.Count, History = h, Elapsed = t };

    public static SolveResult Fail(SolveStatus s, string msg, List<IterationStep>? h = null, TimeSpan t = default, Complex? last = null)
        => new() { Status = s, Message = msg, History = h ?? [], Iterations = h?.Count ?? 0, Elapsed = t, Root = last };
}