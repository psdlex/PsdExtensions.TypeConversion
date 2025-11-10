using System.Globalization;

namespace PsdExtensions.TypeConversion.Numbers;

public static partial class NumberExtensions
{
    private static void ThrowUnsupportedException(Type  type)
        => throw new NotSupportedException($"Type '{type}' is not supported for number conversion.");

    private static object InternalConvertTo(Type type, string value, NumberStyles numberStyles, IFormatProvider? formatProvider)
    {
        GeneratedNumberParsers.StringParsers.TryGetValue(type, out var parser);

        if (parser is null)
            ThrowUnsupportedException(type);

        return parser!(value, numberStyles, formatProvider);
    }

    private static bool InternalTryConvertTo(Type type, string value, NumberStyles numberStyles, IFormatProvider? formatProvider, out object outValue)
    {
        GeneratedNumberParsers.StringTryParsers.TryGetValue(type, out var parser);

        if (parser is null)
            ThrowUnsupportedException(type);

        return parser!(value, numberStyles, formatProvider, out outValue);
    }

    private static bool InternalTryConvertTo<T>(string value, NumberStyles numberStyles, IFormatProvider? formatProvider, out T outValue)
    {
        var ok = InternalTryConvertTo(typeof(T), value, numberStyles, formatProvider, out var v);
        outValue = (T)v;
        return ok;
    }
}