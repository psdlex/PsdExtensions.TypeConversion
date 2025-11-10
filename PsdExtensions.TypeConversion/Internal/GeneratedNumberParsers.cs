using System.Numerics;
using PsdExtensions.TypeConversion.SourceGenerator;

namespace PsdExtensions.TypeConversion.Numbers;

[NumberParser<sbyte>, NumberParser<byte>]
[NumberParser<short>, NumberParser<ushort>]
[NumberParser<int>, NumberParser<uint>]
[NumberParser<long>, NumberParser<ulong>]
[NumberParser<float>, NumberParser<double>, NumberParser<decimal>]
[NumberParser<BigInteger>]
internal static partial class GeneratedNumberParsers;