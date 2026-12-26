using RootFinder.Math.Expressions;
using System.Globalization;
using System.Numerics;
using SysMath = System.Math;

namespace RootFinder.Math.Parser;

public sealed class LatexParser
{
    private readonly string _s;
    private int _i;
    private int _absDepth;
    private LatexParser(string s) => _s = s;

    public static Equation ParseEquation(string latex)
    {
        var p = new LatexParser(Normalize(latex));
        var left = p.ParseExpr();
        if (p.Try("="))
        {
            var right = p.ParseExpr();
            p.ExpectEnd();
            return new Equation(left, right);
        }
        p.ExpectEnd();
        return new Equation(left);
    }

    public static Expression ParseExpression(string latex)
    {
        var p = new LatexParser(Normalize(latex));
        var e = p.ParseExpr();
        p.ExpectEnd();
        return e;
    }

    private static string Normalize(string s)
        => s.Replace("\\left", "").Replace("\\right", "")
            .Replace("\\cdot", "*").Replace("\\times", "*");

    private bool AtEnd => _i >= _s.Length;
    private char Peek => AtEnd ? '\0' : _s[_i];
    private void SkipWs() { while (!AtEnd && char.IsWhiteSpace(_s[_i])) _i++; }
    private bool Try(string tok)
    {
        SkipWs();
        if (_i + tok.Length <= _s.Length &&
            string.CompareOrdinal(_s, _i, tok, 0, tok.Length) == 0)
        { _i += tok.Length; return true; }
        return false;
    }
    private ParseException Err(string msg) => new(msg, _i);
    private void ExpectEnd() { SkipWs(); if (!AtEnd) throw Err($"Лишний фрагмент с позиции {_i}."); }

    private Expression ParseExpr()
    {
        var left = ParseTerm();
        while (true)
        {
            if (Try("+")) left += ParseTerm();
            else if (Try("-")) left -= ParseTerm();
            else break;
        }
        return left;
    }

    private Expression ParseTerm()
    {
        var left = ParseUnary();
        while (true)
        {
            if (Try("*")) left *= ParseUnary();
            else if (Try("/")) left /= ParseUnary();
            else if (StartsAtom()) left *= ParseUnary();   // неявное умножение: 2x, x\sin...
            else break;
        }
        return left;
    }

    private Expression ParseUnary()
    {
        if (Try("-")) return -ParseUnary();
        if (Try("+")) return ParseUnary();
        return ParsePower();
    }

    private Expression ParsePower()
    {
        var b = ParseAtom();
        if (Try("^")) return MakePower(b, ParseExponent());
        return b;
    }
    private Expression ParseExponent()
    {
        SkipWs();
        return Peek == '{' ? ParseGroup() : ParseUnary();
    }
    private static Expression MakePower(Expression b, Expression e)
        => b is Constant c && c.Value == SysMath.E ? Expression.Exp(e) : Expression.Pow(b, e);

    private Expression ParseAtom()
    {
        SkipWs();
        if (AtEnd) throw Err("Неожиданный конец выражения.");
        char c = Peek;
        if (char.IsDigit(c) || c == '.') return ReadNumber();
        if (c == 'i' || c == 'j') { _i++; return Expression.Const(Complex.ImaginaryOne); }
        if (c == 'x') { _i++; return Expression.X; }
        if (c == 'e') { _i++; return Expression.Const(SysMath.E); }
        if (c == '(') { _i++; var e = ParseExpr(); if (!Try(")")) throw Err("Ожидалась ')'."); return e; }
        if (c == '|') return ParseAbs();
        if (c == '{') return ParseGroup();
        if (c == '\\') return ParseCommand();
        throw Err($"Неожиданный символ '{c}'.");
    }

    private Expression ParseCommand()
    {
        var name = ReadCommandName();
        return name switch
        {
            "pi" => Expression.Const(SysMath.PI),
            "frac" => ParseGroup() / ParseGroup(),
            "sqrt" => Expression.Sqrt(ParseGroup()),
            "sin" => Expression.Sin(ParseArg()),
            "cos" => Expression.Cos(ParseArg()),
            "tan" or "tg" => Expression.Tan(ParseArg()),
            "cot" or "ctg" => Expression.Cot(ParseArg()),
            "arcsin" => Expression.Asin(ParseArg()),
            "arccos" => Expression.Acos(ParseArg()),
            "arctan" => Expression.Atan(ParseArg()),
            "arcctg" or "arccot" => Expression.Acot(ParseArg()),
            "operatorname" => ParseOperatorName(),
            "lg" => Expression.Log(Expression.Const(10), ParseArg()),
            "ln" => Expression.Ln(ParseArg()),
            "exp" => Expression.Exp(ParseArg()),
            "log" => ParseLog(),
            _ => throw Err($"Неизвестная команда '\\{name}'.")
        };
    }

    // \operatorname{arcctg}(...) → Acot(...)
    private Expression ParseOperatorName()
    {
        if (!Try("{")) throw Err("Ожидалась '{' после \\operatorname.");
        SkipWs();
        int start = _i;
        while (!AtEnd && Peek != '}') _i++;
        var name = _s[start.._i].Trim();
        if (!Try("}")) throw Err("Ожидалась '}' после имени в \\operatorname.");
        return name switch
        {
            "arcctg" or "arccot" => Expression.Acot(ParseArg()),
            _ => throw Err($"Неизвестная функция '\\operatorname{{{name}}}'.")
        };
    }

    private bool StartsAtom()
    {
        SkipWs();
        if (AtEnd) return false;
        char c = Peek;
        if (c == '|') return _absDepth == 0;
        if (char.IsDigit(c) || c is 'x' or 'e' or 'i' or 'j' or '(' or '{') return true;
        if (c == '\\')
        {
            int j = _i + 1, start = j;
            while (j < _s.Length && char.IsLetter(_s[j])) j++;
            var name = _s[start..j];
            return name is "pi" or "frac" or "sqrt" or "sin" or "cos" or "tan" or "cot" or "lg"
                or "arcsin" or "arccos" or "arctan" or "arcctg" or "arccot" or "operatorname"
                or "ln" or "exp" or "log" or "tg" or "ctg";
        }
        return false;
    }

    private Expression ParseLog()
    {
        Expression b = Expression.Const(10);
        if (Try("_")) b = Peek == '{' ? ParseGroup() : ParseAtom();
        return Expression.Log(b, ParseArg());
    }

    private Expression ParseArg()
    {
        SkipWs();
        if (Peek == '(') { _i++; var e = ParseExpr(); if (!Try(")")) throw Err("Ожидалась ')'."); return e; }
        if (Peek == '{') return ParseGroup();
        if (Peek == '|') return ParseAbs();
        return ParseAtom();
    }
    private Expression ParseAbs()
    {
        _i++;
        _absDepth++;
        var e = ParseExpr();
        _absDepth--;
        if (!Try("|")) throw Err("Ожидалась закрывающая '|'.");
        return Expression.Abs(e);
    }

    private Expression ParseGroup()
    {
        if (!Try("{")) throw Err("Ожидалась '{'.");
        var e = ParseExpr();
        if (!Try("}")) throw Err("Ожидалась '}'.");
        return e;
    }

    private Expression ReadNumber()
    {
        int start = _i;
        while (!AtEnd && (char.IsDigit(Peek) || Peek == '.')) _i++;
        var txt = _s[start.._i];
        if (!double.TryParse(txt, NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
            throw Err($"Некорректное число '{txt}'.");
        return Expression.Const(v);
    }

    private string ReadCommandName()
    {
        _i++; // '\'
        int start = _i;
        while (!AtEnd && char.IsLetter(Peek)) _i++;
        return _s[start.._i];
    }
}