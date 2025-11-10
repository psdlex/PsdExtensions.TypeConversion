using PsdExtensions.TypeConversion.Numbers;
using FluentAssertions;

namespace PsdExtensions.TypeConversion.Tests.General;

public sealed class GeneralStringTests
{
    [Fact]
    public void ConvertTo_FromString_ToInt_ShouldBeSuccessful()
        => "123".ConvertTo<int>().Should().Be(123);

    [Fact]
    public void ConvertTo_FromString_ToUInt_ShouldBeSuccessful()
        => "123".ConvertTo<uint>().Should().Be(123);

    [Fact]
    public void ConvertTo_FromString_ToInt_ShouldBeSuccessful()
        => "123".ConvertTo<int>().Should().Be(123);
}