using Microsoft.CodeAnalysis;

namespace PsdExtensions.TypeConversion.SourceGenerator;

[Generator]
public sealed class AttributeGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(ctx =>
        {
            ctx.AddSource("NumberParserAttribute.g.cs", $$"""
                namespace PsdExtensions.TypeConversion.SourceGenerator;

                [global::System.AttributeUsage(global::System.AttributeTargets.Class, AllowMultiple = true)]
                public sealed class NumberParserAttribute<T> : global::System.Attribute;
                """);
        });
    }
}