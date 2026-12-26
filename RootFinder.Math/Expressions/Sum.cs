namespace RootFinder.Math.Expressions;

using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

internal sealed class Sum : Expression
{
    private readonly Expression[] _terms;
    private Sum(Expression[] terms) => _terms = terms;
    public IReadOnlyList<Expression> Terms => _terms;

    public static Expression Create(params Expression[] exprs) => Create((IEnumerable<Expression>)exprs);

    public static Expression Create(IEnumerable<Expression> exprs)
    {
        var coefs = new Dictionary<Expression, Complex>();
        Complex constant = 0;

        foreach (var e in exprs)
        {
            if (e is Sum s) foreach (var t in s._terms) Accumulate(coefs, ref constant, t); // flatten: (a+(b+c)) → a+b+c
            else Accumulate(coefs, ref constant, e);
        }

        var result = new List<Expression>();
        foreach (var (b, k) in coefs)
        {
            if (k == 0) continue;
            result.Add(k == 1 ? b : Product.Create(k, b));
        }
        result.Sort((a, b) => string.CompareOrdinal(a.ToDisplayString(), b.ToDisplayString()));
        if (constant != 0) result.Add(new Constant(constant));

        return result.Count switch
        {
            0 => new Constant(0),
            1 => result[0],
            _ => new Sum([.. result]),
        };
    }

    private static void Accumulate(Dictionary<Expression, Complex> coefs, ref Complex constant, Expression e)
    {
        switch (e)
        {
            case Constant c:
                constant += c.Value;
                return;
            case Product p:
                {
                    var (k, b) = p.ExtractCoefficient();
                    coefs[b] = coefs.GetValueOrDefault(b) + k;
                    return;
                }
            default:
                coefs[e] = coefs.GetValueOrDefault(e) + 1;
                return;
        }
    }

    public override Complex Evaluate(Complex x, NumberDomain domain = NumberDomain.Complex)
    {
        Complex s = 0;
        foreach (var t in _terms) s += t.Evaluate(x, domain);
        return s;
    }

    public override Expression Derivate() => Create(_terms.Select(t => t.Derivate()));

    public override string ToDisplayString()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < _terms.Length; i++)
        {
            bool first = i == 0;
            bool isConst = _terms[i] is Constant;
            Complex k; Expression b;
            if (isConst) { k = ((Constant)_terms[i]).Value; b = new Constant(1); }
            else { (k, b) = SplitCoefficient(_terms[i]); }

            var ci = CultureInfo.InvariantCulture;

            if (!ComplexFormat.IsReal(k))
            {
                if (!first) sb.Append(" + ");
                if (isConst)
                    sb.Append(ComplexFormat.Format(k));
                else
                    sb.Append('(').Append(ComplexFormat.Format(k)).Append(')').Append(b.ToDisplayString());
                continue;
            }

            double rk = k.Real, ak = System.Math.Abs(rk);
            bool neg = rk < 0;

            if (isConst)
            {
                if (first) { if (neg) sb.Append('-'); sb.Append(ak.ToString("G15", ci)); }
                else { sb.Append(neg ? " - " : " + "); sb.Append(ak.ToString("G15", ci)); }
                continue;
            }

            if (first) { if (neg) sb.Append('-'); }
            else { sb.Append(neg ? " - " : " + "); }
            if (ak != 1) sb.Append(ak.ToString("G15", ci));
            sb.Append(b.ToDisplayString());
        }
        return sb.ToString();
    }
    private static (Complex K, Expression Base) SplitCoefficient(Expression e)
        => e is Product p ? p.ExtractCoefficient() : (1.0, e);

    public override bool Equals(object? obj) => obj is Sum s && MultisetEquals(_terms, s._terms);
    public override int GetHashCode()
    {
        unchecked { int h = 101; foreach (var t in _terms) h += t.GetHashCode(); return h; }
    }
}