using RootFinder.Math;

namespace RootFinder.Models;

public record Result(bool Success, SolveResult? Res, string? ExceptionMessage = null);
