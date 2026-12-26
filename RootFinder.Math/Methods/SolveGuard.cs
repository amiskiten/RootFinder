using System.Numerics;

namespace RootFinder.Math.Methods;

internal static class SolveGuard
{
    public static bool IsReal(Complex z) => System.Math.Abs(z.Imaginary) < 1e-9;
    public static bool Bad(Complex z) => Complex.IsNaN(z) || !Complex.IsFinite(z);

    public static string? RealViolation(NumberDomain d, params Complex[] vals)
    {
        if (d != NumberDomain.Real) return null;
        foreach (var v in vals)
        {
            if (Bad(v) || !IsReal(v))
            {
                return "Функция не вещественнозначна на вещественной оси. Переключитесь в комплексный режим.";
            }
        }

        return null;
    }
}
