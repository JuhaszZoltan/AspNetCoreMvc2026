using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace WorkshopWeb.Tests;

// 34.1: az irányok ellenőrzése.
// A docs/adr mappa döntései, lefuttatható alakban.
public class ArchitectureTests
{
    private static readonly Architecture app =
        new ArchLoader().LoadAssemblies(typeof(Program).Assembly).Build();

    [Theory]
    [InlineData("Models", "Data|Services|Repositories|Queries|Controllers|Features")]
    [InlineData("Data", "Services|Repositories|Queries|Controllers|Features")]
    [InlineData("Services", "Controllers|Live|Features")]
    [InlineData("Shop", "Payments|Archive|Services|Controllers|Features")]
    [InlineData("Payments", "Archive|Services|Controllers|Features")]
    [InlineData("Purchasing", "Shop|Payments|Archive|Controllers|Features")]
    [InlineData("Forum", "Chat|Shop|Services|Controllers|Features")]
    [InlineData("Chat", "Forum|Shop|Services|Controllers|Features")]
    [InlineData("Features", "Controllers|Services|Repositories")]
    public void Folder_DoesNotDependOn(string folder, string forbidden)
    {
        // Egy elírt tiltott név csendben semmit nem tiltana.
        Assert.All(forbidden.Split('|'), name => Assert.Contains(app.Types,
            t => $"{t.Namespace.FullName}.".StartsWith($"WorkshopWeb.{name}.")));

        IArchRule rule = Types().That()
            .ResideInNamespaceMatching($@"^WorkshopWeb\.{folder}(\.|$)")
            .Should().NotDependOnAny(Types().That()
                .ResideInNamespaceMatching($@"^WorkshopWeb\.({forbidden})(\.|$)"));

        rule.Check(app);
    }

    // Ezért lehet a várólistát egyetlen mozdulattal kivenni.
    [Fact]
    public void Features_AreKnownOnlyByTheComposition()
    {
        IArchRule rule = Types().That()
            .ResideInNamespaceMatching(@"^WorkshopWeb\.(?!Features(\.|$)|Migrations)")
            .Should().NotDependOnAny(Types().That()
                .ResideInNamespaceMatching(@"^WorkshopWeb\.Features(\.|$)"));

        rule.Check(app);
    }
}
