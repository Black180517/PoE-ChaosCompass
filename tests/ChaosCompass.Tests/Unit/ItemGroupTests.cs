using ChaosCompass.Domain.Model;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Unit;

/// <summary>Unit-Tests für Gruppenzugehörigkeit und Validierung von Item-Gruppen (REQ-03).</summary>
public class ItemGroupTests
{
    [Theory]
    [Trait("TC", "TC-04")]
    [InlineData("Deafening Essence of Greed", "Essence", true)]
    [InlineData("Essence of Horror", "Essence", false)]
    [InlineData("Deafening Essence of Greed", "Oil", false)]
    public void Matches_RegulaereEssenzen(string name, string category, bool expected)
    {
        var group = TestData.RegularEssences();

        Assert.Equal(expected, group.Matches(TestData.Price(name, 1, category)));
    }

    [Fact]
    [Trait("TC", "TC-04")]
    public void Matches_LeeresMuster_AlleItemsDerKategorie()
    {
        var group = new ItemGroup { Name = "Oils", Category = "oil" };

        Assert.True(group.Matches(TestData.Price("Golden Oil", 1, "Oil")));
        Assert.False(group.Matches(TestData.Price("Golden Oil", 1, "Essence")));
    }

    [Fact]
    public void Validate_GueltigeGruppe_KeineFehler()
    {
        Assert.Empty(TestData.RegularEssences().Validate());
    }

    [Fact]
    [Trait("TC", "TC-05")]
    public void Validate_UngueltigeEingaben_AlleFehlerGemeldet()
    {
        var group = new ItemGroup
        {
            Name = "",
            Category = "",
            NamePattern = "([",
            Weights = { new GroupWeight { ItemName = "X", Weight = 0 } },
        };

        Assert.Equal(4, group.Validate().Count);
    }
}
