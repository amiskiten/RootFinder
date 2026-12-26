namespace RootFinder.Math.Parser;

public sealed class ParseException(string message, int position, int length = 1) : Exception(message)
{
    public int Position { get; } = position;
    public int Length { get; } = length;
}
