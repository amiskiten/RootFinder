using System.Diagnostics;
using System.Numerics;
namespace RootFinder.Math.Methods;

internal sealed class BisectionMethod : NumericalMethodBase
{
    public override Method Id => Method.Bisection;
    public override bool SupportsReal => true;
    public override bool SupportsComplex => false;
    public override InputKind RequiredInput => InputKind.Bracket;
    protected override SolveResult Run(Equation eq, SolveSettings s, MethodInput input)
    {
        var (a, b) = ((BracketInput)input.Value) is var bi ? (bi.A, bi.B) : default;
        var sw = Stopwatch.StartNew(); var h = new List<IterationStep>();
        if (a >= b) return SolveResult.Fail(SolveStatus.InvalidInput, "Нужно a<b.");
        Complex fa = eq.F.Evaluate(a, s.Domain), fb = eq.F.Evaluate(b, s.Domain);
        var v = SolveGuard.RealViolation(s.Domain, fa, fb); if (v != null) return SolveResult.Fail(SolveStatus.InvalidInput, v);
        if (fa.Real * fb.Real > 0) return SolveResult.Fail(SolveStatus.NoSignChange, "Нет смены знака.");
        for (int i = 0; i < s.MaxIterations; i++)
        {
            double m = (a + b) / 2; Complex fm = eq.F.Evaluate(m, s.Domain);
            double w = (b - a) / 2;
            h.Add(new IterationStep { Index = i + 1, X = m, Fx = fm, Error = w });
            if (w < s.Tolerance || fm.Magnitude < s.Tolerance) return SolveResult.Success(m, h, sw.Elapsed);
            if (fa.Real * fm.Real < 0) { b = m; } else { a = m; fa = fm; }
        }
        return SolveResult.Fail(SolveStatus.IterationLimit, "Лимит итераций.", h, sw.Elapsed, (a + b) / 2);
    }
}