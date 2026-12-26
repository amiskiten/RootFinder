using System.Numerics;

namespace RootFinder.Math.Expressions;

internal sealed class Product : Expression
{
    private readonly Expression[] _factors;
    private Product(Expression[] factors) => _factors = factors;
    public IReadOnlyList<Expression> Factors => _factors;

    public static Expression Create(params Expression[] exprs) => Create((IEnumerable<Expression>)exprs);

    public static Expression Create(IEnumerable<Expression> exprs)
    {
        Complex k = 1;
        var factors = new List<Expression>();

        foreach (var e in exprs)
        {
            switch (e)
            {
                case Constant c: k *= c.Value; break;
                case Product p:
                    foreach (var f in p._factors)
                        if (f is Constant fc) k *= fc.Value; else factors.Add(f);
                    break;
                default: factors.Add(e); break;
            }
        }

        if (k == 0) return new Constant(0);
        if (factors.Count == 0) return new Constant(k);
        if (k != 1) factors.Insert(0, new Constant(k));
        return factors.Count == 1 ? factors[0] : new Product([.. factors]);
    }

    internal (Complex K, Expression Base) ExtractCoefficient()
    {
        if (_factors[0] is Constant c)
        {
            var rest = _factors[1..];
            return (c.Value, rest.Length == 1 ? rest[0] : new Product(rest));
        }
        return (1.0, this);
    }

    public override Complex Evaluate(Complex x, NumberDomain domain = NumberDomain.Complex)
    {
        Complex p = 1;
        foreach (var f in _factors) p *= f.Evaluate(x, domain);
        return p;
    }

    // (f1·f2·…·fn)' = Σ f1·…·fi'·…·fn
    public override Expression Derivate()
    {
        var terms = new Expression[_factors.Length];
        for (int i = 0; i < _factors.Length; i++)
        {
            var fs = new Expression[_factors.Length];
            for (int j = 0; j < _factors.Length; j++)
                fs[j] = j == i ? _factors[j].Derivate() : _factors[j];
            terms[i] = Create(fs);
        }
        return Sum.Create(terms);
    }

    public override string ToDisplayString()
        => string.Join(" * ", _factors.Select(f => f is Sum ? $"({f})" : f.ToDisplayString()));

    public override bool Equals(object? obj) => obj is Product p && MultisetEquals(_factors, p._factors);
    public override int GetHashCode()
    {
        unchecked { int h = 211; foreach (var f in _factors) h += f.GetHashCode(); return h; }
    }
}