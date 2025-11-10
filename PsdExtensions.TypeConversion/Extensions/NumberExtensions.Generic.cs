using System.Globalization;

namespace PsdExtensions.TypeConversion.Numbers;

partial class NumberExtensions
{
    public static T ConvertTo<T>(this string value)
        => (T)InternalConvertTo(typeof(T), value, NumberStyles.None, null);

    public static T ConvertTo<T>(this string value, NumberStyles numberStyles)
        => (T)InternalConvertTo(typeof(T), value, numberStyles, null);

    public static T ConvertTo<T>(this string value, NumberStyles numberStyles, IFormatProvider formatProvider)
        => (T)InternalConvertTo(typeof(T), value, numberStyles, formatProvider);

    public static bool TryConvertTo<T>(this string value, out T result)
        => InternalTryConvertTo<T>(value, NumberStyles.None, null, out result);

    public static bool TryConvertTo<T>(this string value, NumberStyles numberStyles, out T result)
        => InternalTryConvertTo<T>(value, numberStyles, null, out result);

    public static bool TryConvertTo<T>(this string value, NumberStyles numberStyles, IFormatProvider formatProvider, out T result)
        => InternalTryConvertTo<T>(value, numberStyles, formatProvider, out result);
}