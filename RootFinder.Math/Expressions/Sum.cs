namespace RootFinder.Math.Expressions;

using System.Text;

internal sealed class Sum : Expression
{
    private readonly Expression[] _terms;
    private Sum(Expression[] terms) => _terms = terms;
    public IReadOnlyList<Expression> Terms => _terms;

    public static Expression Create(params Expression[] exprs) => Create((IEnumerable<Expression>)exprs);

    public static Expression Create(IEnumerable<Expression> exprs)
    {
        var coefs = new Dictionary<Expression, double>();
        double constant = 0;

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

    private static void Accumulate(Dictionary<Expression, double> coefs, ref double constant, Expression e)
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

    public override double Evaluate(double x)
    {
        double s = 0;
        foreach (var t in _terms) s += t.Evaluate(x);
        return s;
    }

    public override Expression Derivate() => Create(_terms.Select(t => t.Derivate()));

    public override string ToDisplayString()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < _terms.Length; i++)
        {
            double k; Expression b;
            if (_terms[i] is Constant c) { k = c.Value; b = new Constant(1); }
            else { (k, b) = SplitCoefficient(_terms[i]); }

            bool neg = k < 0;
            if (i == 0) { if (neg) sb.Append('-'); }
            else
            {
                sb.Append(neg ? " - " : " + ");
            }

            double ak = System.Math.Abs(k);
            sb.Append((ak == 1 ? b : Product.Create(ak, b)).ToDisplayString());
        }
        return sb.ToString();
    }

    private static (double K, Expression Base) SplitCoefficient(Expression e)
        => e is Product p ? p.ExtractCoefficient() : (1.0, e);

    public override bool Equals(object? obj) => obj is Sum s && MultisetEquals(_terms, s._terms);
    public override int GetHashCode()
    {
        unchecked { int h = 101; foreach (var t in _terms) h += t.GetHashCode(); return h; }
    }
}