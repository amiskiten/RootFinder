using System.Globalization;
using System.Numerics;
using static System.Math;

namespace RootFinder.Math;

public static class ComplexFormat
{
    const double Tol = 1e-15;

    public static string Format(Complex z)
    {
        double re = z.Real, im = z.Imaginary;
        bool reZero = Abs(re) < Tol, imZero = Abs(im) < Tol;
        var ci = CultureInfo.InvariantCulture;

        if (imZero) return re.ToString("G15", ci);
        if (reZero)
        {
            if (im == 1) return "i";
            if (im == -1) return "-i";
            return im.ToString("G15", ci) + "i";
        }
        var s = re.ToString("G15", ci);
        if (im > 0) s += " + " + (im == 1 ? "" : im.ToString("G15", ci)) + "i";
        else s += " - " + (im == -1 ? "" : Abs(im).ToString("G15", ci)) + "i";
        return s;
    }

    public static bool IsReal(Complex z) => Abs(z.Imaginary) < Tol;
}