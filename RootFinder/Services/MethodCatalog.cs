using RootFinder.Math;

namespace RootFinder.Services;

public static class MethodCatalog
{
    public static string Title(Method m) => m switch
    {
        Method.Bisection => "Метод половинного деления",
        Method.RegulaFalsi => "Метод хорд",
        Method.Newton => "Метод Ньютона (касательных)",
        Method.Secant => "Метод секущих",
        Method.FixedPoint => "Метод простой итерации",
        _ => m.ToString()
    };
    public static string Description(Method m) => m switch
    {
        Method.Bisection => "Надёжный, линейная сходимость, нужна смена знака на [a,b].",
        Method.RegulaFalsi => "Bracket-метод, быстрее бисекции за счёт хорды.",
        Method.Newton => "Квадратичная сходимость, использует f'(x).",
        Method.Secant => "Сверхлинейная сходимость без производной, две точки.",
        Method.FixedPoint => "Релаксация x−λf(x), линейная сходимость.",
        _ => ""
    };
}