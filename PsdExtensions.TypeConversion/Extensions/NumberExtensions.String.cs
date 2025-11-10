using System.Globalization;

namespace PsdExtensions.TypeConversion.Numbers;

partial class NumberExtensions
{
    public static T ConvertTo<T>(this string value)
        => InternalConvertTo<T>(value, NumberStyles.None, null);

    public static T ConvertTo<T>(this string value, NumberStyles numberStyles)
        => InternalConvertTo<T>(value, numberStyles, null);

    public static T ConvertTo<T>(this string value, NumberStyles numberStyles, IFormatProvider formatProvider)
        => InternalConvertTo<T>(value, numberStyles, formatProvider);

    public static bool TryConvertTo<T>(this string value, out T outValue)
        => InternalTryConvertTo<T>(value, NumberStyles.None, null, out outValue);

    public static bool TryConvertTo<T>(this string value, NumberStyles numberStyles, out T outValue)
        => InternalTryConvertTo<T>(value, numberStyles, null, out outValue);

    public static bool TryConvertTo<T>(this string value, NumberStyles numberStyles, IFormatProvider formatProvider, out T outValue)
        => TryConvertTo<T>(value, numberStyles, formatProvider, out outValue);

    private static T InternalConvertTo<T>(this string value, NumberStyles numberStyles, IFormatProvider? formatProvider)
    {
        GeneratedNumberParsers.StringParsers.TryGetValue(typeof(T), out var parser);

        if (parser is null)
            ThrowUnsupportedException<T>();

        return (T)parser!(value, numberStyles, formatProvider);
    }

    private static bool InternalTryConvertTo<T>(this string value, NumberStyles numberStyles, IFormatProvider? formatProvider, out T outValue)
    {
        GeneratedNumberParsers.StringTryParsers.TryGetValue(typeof(T), out var parser);

        if (parser is null)
            ThrowUnsupportedException<T>();

        var ok = parser!(value, numberStyles, formatProvider, out var v);
        outValue = (T)v;
        return ok;
    }
}