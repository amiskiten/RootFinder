using System.Diagnostics;
using System.Numerics;

namespace RootFinder.Math.Methods;

internal sealed class SecantMethod : NumericalMethodBase
{
    public override Method Id => Method.Secant;
    public override bool SupportsReal => true;
    public override bool SupportsComplex => true;
    public override InputKind RequiredInput => InputKind.TwoPoint;
    protected override SolveResult Run(Equation eq, SolveSettings s, MethodInput input)
    {
        var tp = (TwoPointInput)input.Value; Complex z0 = tp.Z0, z1 = tp.Z1;
        var sw = Stopwatch.StartNew(); var h = new List<IterationStep>();
        Complex f0 = eq.F.Evaluate(z0, s.Domain), f1 = eq.F.Evaluate(z1, s.Domain);
        var v = SolveGuard.RealViolation(s.Domain, z0, z1, f0, f1); if (v != null) return SolveResult.Fail(SolveStatus.InvalidInput, v);
        for (int i = 0; i < s.MaxIterations; i++)
        {
            Complex d = f1 - f0;
            if (d.Magnitude < 1e-14) return SolveResult.Fail(SolveStatus.Diverged, "Секущая вырождена.", h, sw.Elapsed, z1);
            Complex z2 = z1 - (f1 * (z1 - z0) / d); Complex f2 = eq.F.Evaluate(z2, s.Domain);
            double err = (z2 - z1).Magnitude;
            h.Add(new IterationStep { Index = i + 1, X = z2, Fx = f2, Error = err });
            var v2 = SolveGuard.RealViolation(s.Domain, z2, f2); if (v2 != null) return SolveResult.Fail(SolveStatus.InvalidInput, v2, h, sw.Elapsed, z2);
            if (err < s.Tolerance && f2.Magnitude < s.Tolerance) return SolveResult.Success(z2, h, sw.Elapsed);
            z0 = z1; f0 = f1; z1 = z2; f1 = f2;
        }
        return SolveResult.Fail(SolveStatus.IterationLimit, "Лимит итераций.", h, sw.Elapsed, z1);
    }
}