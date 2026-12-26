namespace RootFinder.Math;

public sealed class SolveSettings
{
    public NumberDomain Domain { get; init; } = NumberDomain.Real;
    public double Tolerance { get; init; } = 1e-6;
    public int MaxIterations { get; init; } = 100;
}
