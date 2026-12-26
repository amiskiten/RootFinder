namespace RootFinder.Math;

public interface INumericalMethod
{
    Method Id { get; }
    bool SupportsReal { get; }
    bool SupportsComplex { get; }
    InputKind RequiredInput { get; }
    SolveResult Solve(Equation eq, SolveSettings s, MethodInput input);
}