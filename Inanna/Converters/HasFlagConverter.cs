using System.Globalization;
using Avalonia.Data.Converters;

namespace Inanna.Converters;

public sealed class HasFlagConverter : IValueConverter
{
    public static readonly HasFlagConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
        {
            return false;
        }

        var flags = System.Convert.ToUInt64(value);
        var flag = System.Convert.ToUInt64(parameter);

        return (flags & flag) == flag;
    }

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture
    )
    {
        throw new NotSupportedException();
    }
}

public sealed class NotHasFlagConverter : IValueConverter
{
    public static readonly NotHasFlagConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
        {
            return false;
        }

        var flags = System.Convert.ToUInt64(value);
        var flag = System.Convert.ToUInt64(parameter);

        return (flags & flag) != flag;
    }

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture
    )
    {
        throw new NotSupportedException();
    }
}
