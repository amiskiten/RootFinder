using Avalonia.Data.Converters;
using RootFinder.Math;
using System;
using System.Globalization;

namespace RootFinder.Services;

internal class ResultStatusConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not SolveStatus status) return "-";
        return status switch
        {
            SolveStatus.Converged => "Сошёлся",
            SolveStatus.IterationLimit => "Лимит итераций",
            SolveStatus.NoSignChange => "Нету изменения знака",
            SolveStatus.Diverged => "Не сошёлся",
            SolveStatus.InvalidInput => "Неверный ввод",
            _ => "-"
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
