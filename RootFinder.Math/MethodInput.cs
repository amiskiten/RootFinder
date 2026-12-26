using System.Numerics;

namespace RootFinder.Math;

public readonly union MethodInput(BracketInput, PointInput, TwoPointInput);
public readonly record struct BracketInput(double A, double B);
public readonly record struct PointInput(Complex Z0);
public readonly record struct TwoPointInput(Complex Z0, Complex Z1);