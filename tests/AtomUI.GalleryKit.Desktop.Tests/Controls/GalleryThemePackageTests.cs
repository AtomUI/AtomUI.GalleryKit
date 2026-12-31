using System.Reflection;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Schema;
using Shouldly;
using Xunit;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class GalleryThemePackageTests
{
    private static readonly Assembly Desktop = typeof(ShowCasePanel).Assembly;

    [Fact]
    public void Desktop_Declares_Tokens_Without_Language_Or_Value_Package_Dependencies()
    {
        RuleArguments(Desktop).ShouldBeEmpty();
        Desktop.GetCustomAttributes<CoversTokenSchemaAttribute>().ShouldBeEmpty();
        Desktop.GetReferencedAssemblies().ShouldNotContain(reference =>
            reference.Name!.StartsWith("AtomUI.DesignLanguages.", StringComparison.Ordinal) ||
            reference.Name.Contains(".Themes.", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("AntDesign", typeof(AntDesignLanguage), typeof(AntDesignToken))]
    [InlineData("PrimeNG", typeof(PrimeNGLanguage), typeof(PrimeNGToken))]
    [InlineData("Shadcn", typeof(ShadcnLanguage), typeof(ShadcnToken))]
    public void Each_Language_Covers_The_Entire_Desktop_Schema_Once(string name, Type language, Type token)
    {
        var assembly = Assembly.Load($"AtomUI.GalleryKit.Desktop.Themes.{name}");
        assembly.GetCustomAttribute<DesignLanguageThemePackageAttribute>()!.LanguageType.ShouldBe(language);
        var coverage = assembly.GetCustomAttributes<CoversTokenSchemaAttribute>().Single();
        coverage.AssemblyName.ShouldBe(Desktop.GetName().Name);
        coverage.Digest.ShouldBe(Desktop.GetCustomAttribute<TokenSchemaDigestAttribute>()!.Digest);

        var declarations = Desktop.GetExportedTypes()
            .Where(type => type.IsSealed && type.IsDefined(typeof(ControlDesignTokenAttribute)))
            .OrderBy(type => type.FullName).ToArray();
        declarations.ShouldNotBeEmpty();
        var rules = RuleArguments(assembly).ToArray();
        rules.ShouldAllBe(pair => pair[0] == token);
        rules.Select(pair => pair[1]).OrderBy(type => type.FullName).ToArray().ShouldBe(declarations);
    }

    private static IEnumerable<Type[]> RuleArguments(Assembly assembly)
    {
        return assembly.GetTypes()
            .SelectMany(type => type.GetInterfaces())
            .Where(type => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IControlTokenRule<,>))
            .Select(type => type.GetGenericArguments());
    }
}
