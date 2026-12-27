using Avalonia.Data.Converters;
using RootFinder.Math;
using System;
using System.Globalization;
using System.Numerics;

namespace RootFinder.Services;

internal class NumberConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not null && value is Complex complex)
            return ComplexFormat.Format(complex);
        else return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => value;
}
