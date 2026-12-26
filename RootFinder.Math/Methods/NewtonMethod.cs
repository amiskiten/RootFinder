using System.Diagnostics;
using System.Numerics;

namespace RootFinder.Math.Methods;

internal sealed class NewtonMethod : NumericalMethodBase
{
    public override Method Id => Method.Newton;
    public override bool SupportsReal => true;
    public override bool SupportsComplex => true;
    public override InputKind RequiredInput => InputKind.Point;
    protected override SolveResult Run(Equation eq, SolveSettings s, MethodInput input)
    {
        Complex z = ((PointInput)input.Value).Z0;
        var sw = Stopwatch.StartNew(); var h = new List<IterationStep>();
        for (int i = 0; i < s.MaxIterations; i++)
        {
            Complex fz = eq.F.Evaluate(z, s.Domain), fp = eq.FPrime.Evaluate(z, s.Domain);
            var v = SolveGuard.RealViolation(s.Domain, z, fz, fp); if (v != null) return SolveResult.Fail(SolveStatus.InvalidInput, v, h, sw.Elapsed, z);
            if (SolveGuard.Bad(fz) || SolveGuard.Bad(fp)) return SolveResult.Fail(SolveStatus.InvalidInput, "f/f' не определены.", h, sw.Elapsed, z);
            if (fp.Magnitude < 1e-14) return SolveResult.Fail(SolveStatus.Diverged, "f'(z)≈0.", h, sw.Elapsed, z);
            Complex zn = z - (fz / fp); double err = (zn - z).Magnitude;
            Complex fn = eq.F.Evaluate(zn, s.Domain);
            h.Add(new IterationStep { Index = i + 1, X = zn, Fx = fn, Error = err });
            if (err < s.Tolerance && fn.Magnitude < s.Tolerance) return SolveResult.Success(zn, h, sw.Elapsed);
            z = zn;
        }
        return SolveResult.Fail(SolveStatus.IterationLimit, "Лимит итераций.", h, sw.Elapsed, z);
    }
}