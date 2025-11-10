using System.Globalization;

namespace PsdExtensions.TypeConversion.Numbers;

partial class NumberExtensions
{
    public static object ConvertTo(this string value, Type targetType)
        => InternalConvertTo(targetType, value, NumberStyles.None, null);

    public static object ConvertTo(this string value, Type targetType, NumberStyles numberStyles)
        => InternalConvertTo(targetType, value, numberStyles, null);

    public static object ConvertTo(this string value, Type targetType, NumberStyles numberStyles, IFormatProvider formatProvider)
        => InternalConvertTo(targetType, value, numberStyles, formatProvider);

    public static bool TryConvertTo(this string value, Type targetType, out object result)
        => InternalTryConvertTo(targetType, value, NumberStyles.None, null, out result);

    public static bool TryConvertTo(this string value, Type targetType, NumberStyles numberStyles, out object result)
        => InternalTryConvertTo(targetType, value, numberStyles, null, out result);

    public static bool TryConvertTo(this string value, Type targetType, NumberStyles numberStyles, IFormatProvider formatProvider, out object result)
        => InternalTryConvertTo(targetType, value, numberStyles, formatProvider, out result);
}