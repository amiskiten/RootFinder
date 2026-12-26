using System.Diagnostics;
using System.Numerics;

namespace RootFinder.Math.Methods;

internal sealed class FixedPointMethod : NumericalMethodBase
{
    public override Method Id => Method.FixedPoint;
    public override bool SupportsReal => true;
    public override bool SupportsComplex => true;
    public override InputKind RequiredInput => InputKind.Point;
    protected override SolveResult Run(Equation eq, SolveSettings s, MethodInput input)
    {
        Complex z = ((PointInput)input.Value).Z0;
        var sw = Stopwatch.StartNew(); var h = new List<IterationStep>();
        Complex fp0 = eq.FPrime.Evaluate(z, s.Domain);
        Complex lambda = fp0.Magnitude > 1e-14 ? 1 / fp0 : new Complex(0.1, 0);
        for (int i = 0; i < s.MaxIterations; i++)
        {
            Complex fz = eq.F.Evaluate(z, s.Domain);
            var v = SolveGuard.RealViolation(s.Domain, z, fz); if (v != null) return SolveResult.Fail(SolveStatus.InvalidInput, v, h, sw.Elapsed, z);
            Complex zn = z - (lambda * fz); double err = (zn - z).Magnitude;
            Complex fn = eq.F.Evaluate(zn, s.Domain);
            h.Add(new IterationStep { Index = i + 1, X = zn, Fx = fn, Error = err });
            if (err < s.Tolerance && fn.Magnitude < s.Tolerance) return SolveResult.Success(zn, h, sw.Elapsed);
            z = zn;
        }
        return SolveResult.Fail(SolveStatus.IterationLimit, "Лимит итераций.", h, sw.Elapsed, z);
    }
}
