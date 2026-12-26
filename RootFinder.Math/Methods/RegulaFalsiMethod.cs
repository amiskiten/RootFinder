using System.Diagnostics;
using System.Numerics;

namespace RootFinder.Math.Methods;

internal sealed class RegulaFalsiMethod : NumericalMethodBase
{
    public override Method Id => Method.RegulaFalsi;
    public override bool SupportsReal => true;
    public override bool SupportsComplex => false;
    public override InputKind RequiredInput => InputKind.Bracket;
    protected override SolveResult Run(Equation eq, SolveSettings s, MethodInput input)
    {
        var bi = (BracketInput)input.Value; double a = bi.A, b = bi.B;
        var sw = Stopwatch.StartNew(); var h = new List<IterationStep>();
        if (a >= b) return SolveResult.Fail(SolveStatus.InvalidInput, "Нужно a<b.");
        Complex fa = eq.F.Evaluate(a, s.Domain), fb = eq.F.Evaluate(b, s.Domain);
        var v = SolveGuard.RealViolation(s.Domain, fa, fb); if (v != null) return SolveResult.Fail(SolveStatus.InvalidInput, v);
        if (fa.Real * fb.Real > 0) return SolveResult.Fail(SolveStatus.NoSignChange, "Нет смены знака.");
        double prev = double.NaN;
        for (int i = 0; i < s.MaxIterations; i++)
        {
            double m = ((a * fb.Real) - (b * fa.Real)) / (fb.Real - fa.Real);
            Complex fm = eq.F.Evaluate(m, s.Domain);
            double err = double.IsNaN(prev) ? double.PositiveInfinity : System.Math.Abs(m - prev);
            h.Add(new IterationStep { Index = i + 1, X = m, Fx = fm, Error = err });
            if (fm.Magnitude < s.Tolerance || err < s.Tolerance) return SolveResult.Success(m, h, sw.Elapsed);
            if (fa.Real * fm.Real < 0) { b = m; fb = fm; } else { a = m; fa = fm; }
            prev = m;
        }
        return SolveResult.Fail(SolveStatus.IterationLimit, "Лимит итераций.", h, sw.Elapsed, prev);
    }
}
