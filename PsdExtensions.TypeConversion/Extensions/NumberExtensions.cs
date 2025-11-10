namespace PsdExtensions.TypeConversion.Numbers;

public static partial class NumberExtensions
{
    private static void ThrowUnsupportedException<T>()
        => throw new NotSupportedException($"Type '{typeof(T)}' is not supported for number conversion.");
}