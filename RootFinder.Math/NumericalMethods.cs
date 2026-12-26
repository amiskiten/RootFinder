using RootFinder.Math.Methods;
namespace RootFinder.Math;

public static class NumericalMethods
{
    public static INumericalMethod Create(Method m) => m switch
    {
        Method.Bisection => new BisectionMethod(),
        Method.RegulaFalsi => new RegulaFalsiMethod(),
        Method.Newton => new NewtonMethod(),
        Method.Secant => new SecantMethod(),
        Method.FixedPoint => new FixedPointMethod(),
        _ => throw new ArgumentOutOfRangeException(nameof(m))
    };
    public static IReadOnlyList<INumericalMethod> All { get; } =
        [Create(Method.Bisection), Create(Method.RegulaFalsi), Create(Method.Newton), Create(Method.Secant), Create(Method.FixedPoint)];
    public static IEnumerable<INumericalMethod> For(NumberDomain d) =>
        All.Where(m => d == NumberDomain.Real ? m.SupportsReal : m.SupportsComplex);
}