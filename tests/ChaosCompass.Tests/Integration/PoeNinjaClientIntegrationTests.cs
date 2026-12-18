using System.Net;
using ChaosCompass.Application.Ports;
using ChaosCompass.Infrastructure.PoeNinja;
using Microsoft.Extensions.Options;

namespace ChaosCompass.Tests.Integration;

/// <summary>Integrationstests des poe.ninja-Clients mit simuliertem HTTP (REQ-01, REQ-02, NFR-03, ADR-04).</summary>
public class PoeNinjaClientIntegrationTests
{
    private const string CurrencyJson = """{ "lines": [ { "currencyTypeName": "Divine Orb", "chaosEquivalent": 150 }, { "currencyTypeName": "Golden Oil", "chaosEquivalent": 99 } ] }""";
    private const string ItemJson = """{ "core": { "primary": "chaos" }, "items": [ { "id": "golden-oil", "name": "Golden Oil" } ], "lines": [ { "id": "golden-oil", "primaryValue": 8 } ] }""";

    private const string GemJson = """{ "lines": [ { "name": "Greater Multistrike Support", "chaosValue": 50, "gemLevel": 1 } ] }""";

    private static PoeNinjaClient CreateClient(FakeHttpHandler handler, TimeSpan? timeout = null)
    {
        var options = new PoeNinjaOptions();
        options.CurrencyTypes.Clear();
        options.CurrencyTypes.Add("Currency");
        options.ItemTypes.Clear();
        options.ItemTypes.Add("Oil");
        options.StashItemTypes.Clear();
        options.StashItemTypes.Add("SkillGem");
        var http = new HttpClient(handler) { BaseAddress = options.BaseUrl, Timeout = timeout ?? TimeSpan.FromSeconds(10) };
        return new PoeNinjaClient(http, Options.Create(options));
    }

    [Fact]
    [Trait("TC", "TC-26")]
    public async Task Fetch_Erfolg_LiefertPreiseUndDivineKurs()
    {
        var handler = new FakeHttpHandler(r => Task.FromResult(FakeHttpHandler.Json(
            r.RequestUri!.AbsolutePath.Contains("currency", StringComparison.Ordinal) ? CurrencyJson
            : r.RequestUri!.AbsolutePath.Contains("/item/", StringComparison.Ordinal) ? GemJson : ItemJson)));

        var snapshot = await CreateClient(handler).FetchAsync("Settlers of Kalguur", CancellationToken.None);

        Assert.Equal(150m, snapshot.DivineChaosRate);
        Assert.Contains(snapshot.Prices, p => p.ItemName == "Golden Oil" && p.ChaosValue == 8m && p.Category == "Oil");
        Assert.Contains(snapshot.Prices, p => p.ItemName == "Chaos Orb" && p.ChaosValue == 1m);
        Assert.Contains(snapshot.Prices, p => p.ItemName == "Greater Multistrike Support" && p.ChaosValue == 50m && p.Category == "SkillGem");
        Assert.Single(snapshot.Prices, p => p.ItemName == "Golden Oil"); // Exchange-Preis hat Vorrang, keine Duplikate
        Assert.Equal(3, handler.Requests.Count);
        Assert.All(handler.Requests, u => Assert.Contains("league=Settlers%20of%20Kalguur", u.Query, StringComparison.Ordinal));
    }

    [Theory]
    [Trait("TC", "TC-27")]
    [InlineData(HttpStatusCode.TooManyRequests, "429")]
    [InlineData(HttpStatusCode.ServiceUnavailable, "503")]
    [InlineData(HttpStatusCode.NotFound, "404")]
    [InlineData(HttpStatusCode.InternalServerError, "500")]
    public async Task Fetch_HttpFehler_VerstaendlicheMeldung(HttpStatusCode status, string expected)
    {
        var handler = new FakeHttpHandler(_ => Task.FromResult(FakeHttpHandler.Json("{}", status)));

        var ex = await Assert.ThrowsAsync<MarketDataUnavailableException>(() => CreateClient(handler).FetchAsync("L", CancellationToken.None));

        Assert.Contains(expected, ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("TC", "TC-27")]
    public async Task Fetch_KeineVerbindung_HinweisAufInternet()
    {
        var handler = new FakeHttpHandler(_ => throw new HttpRequestException("DNS"));

        var ex = await Assert.ThrowsAsync<MarketDataUnavailableException>(() => CreateClient(handler).FetchAsync("L", CancellationToken.None));

        Assert.Contains("Internetverbindung", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("TC", "TC-41")]
    public async Task Leagues_AbrufUndFehlerbehandlung()
    {
        var ok = new FakeHttpHandler(_ => Task.FromResult(FakeHttpHandler.Json("""[ { "id": "Covens", "name": "Covens" } ]""")));
        var leagues = await CreateClient(ok).GetLeaguesAsync(CancellationToken.None);
        Assert.Equal("Covens", Assert.Single(leagues));
        Assert.EndsWith("/poe1/api/economy/leagues", Assert.Single(ok.Requests).AbsolutePath, StringComparison.Ordinal);

        var notFound = new FakeHttpHandler(_ => Task.FromResult(FakeHttpHandler.Json("{}", System.Net.HttpStatusCode.NotFound)));
        await Assert.ThrowsAsync<MarketDataUnavailableException>(() => CreateClient(notFound).GetLeaguesAsync(CancellationToken.None));

        var broken = new FakeHttpHandler(_ => Task.FromResult(FakeHttpHandler.Json("<html/>")));
        var ex = await Assert.ThrowsAsync<MarketDataUnavailableException>(() => CreateClient(broken).GetLeaguesAsync(CancellationToken.None));
        Assert.Contains("League-Liste", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("TC", "TC-28")]
    public async Task Fetch_Timeout_MeldungMitSekunden()
    {
        var handler = new FakeHttpHandler(async r =>
        {
            await Task.Delay(TimeSpan.FromSeconds(5));
            return FakeHttpHandler.Json(CurrencyJson);
        });

        var ex = await Assert.ThrowsAsync<MarketDataUnavailableException>(
            () => CreateClient(handler, TimeSpan.FromMilliseconds(100)).FetchAsync("L", CancellationToken.None));

        Assert.Contains("10 Sekunden", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("TC", "TC-29")]
    public async Task Fetch_UngueltigesJson_FormatFehler()
    {
        var handler = new FakeHttpHandler(_ => Task.FromResult(FakeHttpHandler.Json("<html>Wartung</html>")));

        var ex = await Assert.ThrowsAsync<MarketDataUnavailableException>(() => CreateClient(handler).FetchAsync("L", CancellationToken.None));

        Assert.Contains("unerwartetes Format", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Fetch_LeereAntworten_HinweisAufLeagueName()
    {
        var handler = new FakeHttpHandler(_ => Task.FromResult(FakeHttpHandler.Json("""{ "items": [], "lines": [] }""")));

        var ex = await Assert.ThrowsAsync<MarketDataUnavailableException>(() => CreateClient(handler).FetchAsync("Tippfehler", CancellationToken.None));

        Assert.Contains("League-Name", ex.Message, StringComparison.Ordinal);
    }
}
