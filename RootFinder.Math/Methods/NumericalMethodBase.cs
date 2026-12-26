namespace RootFinder.Math.Methods;

internal abstract class NumericalMethodBase : INumericalMethod
{
    public abstract Method Id { get; }
    public abstract bool SupportsReal { get; }
    public abstract bool SupportsComplex { get; }
    public abstract InputKind RequiredInput { get; }

    public SolveResult Solve(Equation eq, SolveSettings s, MethodInput input)
    {
        if (!(s.Domain == NumberDomain.Real ? SupportsReal : SupportsComplex))
            return SolveResult.Fail(SolveStatus.InvalidInput, "Режим не поддерживается этим методом.");
        bool ok = RequiredInput switch
        {
            InputKind.Bracket => input is BracketInput,
            InputKind.Point => input is PointInput,
            InputKind.TwoPoint => input is TwoPointInput,
            _ => false
        };
        if (!ok) return SolveResult.Fail(SolveStatus.InvalidInput, "Неверный тип входных данных для метода.");
        return Run(eq, s, input);
    }
    protected abstract SolveResult Run(Equation eq, SolveSettings s, MethodInput input);
}