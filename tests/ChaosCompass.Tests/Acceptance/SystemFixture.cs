using System.Net;
using ChaosCompass.Application.Services;
using ChaosCompass.Infrastructure.Persistence;
using ChaosCompass.Infrastructure.PoeNinja;
using ChaosCompass.Tests.Integration;
using ChaosCompass.Tests.TestDoubles;
using Microsoft.Extensions.Options;

namespace ChaosCompass.Tests.Acceptance;

/// <summary>
/// Baut das komplette System ohne UI zusammen: echte Services, echte SQLite-Datenbank, echter poe.ninja-Client.
/// Nur die HTTP-Antworten von poe.ninja werden simuliert.
/// </summary>
public sealed class SystemFixture : IDisposable
{
    private readonly SqliteFixture _db = new();
    private readonly AppDbContext _context;

    public SystemFixture()
    {
        _context = _db.CreateContext();
        Handler = new FakeHttpHandler(Respond);
        var options = new PoeNinjaOptions();
        var client = new PoeNinjaClient(new HttpClient(Handler) { BaseAddress = options.BaseUrl }, Options.Create(options));

        var strategies = new EfStrategyRepository(_context);
        var groups = new EfItemGroupRepository(_context);
        var snapshots = new EfMarketSnapshotRepository(_context);
        var manual = new EfManualPriceRepository(_context);

        Strategies = new StrategyService(strategies);
        Groups = new ItemGroupService(groups, snapshots, manual);
        Ranking = new RankingService(strategies, groups, snapshots, manual);
        History = new HistoryService(snapshots);
        MarketData = new MarketDataService(client, snapshots, strategies, groups, manual, Clock);
        ManualPrices = new ManualPriceService(manual, Clock);
    }

    public FixedTimeProvider Clock { get; } = new();
    public FakeHttpHandler Handler { get; }
    public StrategyService Strategies { get; }
    public ItemGroupService Groups { get; }
    public RankingService Ranking { get; }
    public HistoryService History { get; }
    public MarketDataService MarketData { get; }
    public ManualPriceService ManualPrices { get; }

    /// <summary>Simulierter HTTP-Status (z. B. 503 für Ausfall).</summary>
    public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;

    /// <summary>Divine-Kurs in der simulierten Antwort.</summary>
    public decimal DivineRate { get; set; } = 200m;

    /// <summary>Preis regulärer Essenzen in der simulierten Antwort.</summary>
    public decimal EssencePrice { get; set; } = 3m;

    public SqliteFixture Database => _db;

    public void Dispose()
    {
        _context.Dispose();
        _db.Dispose();
    }

    private Task<HttpResponseMessage> Respond(HttpRequestMessage request)
    {
        if (Status != HttpStatusCode.OK)
        {
            return Task.FromResult(FakeHttpHandler.Json("{}", Status));
        }

        if (request.RequestUri!.AbsolutePath.EndsWith("/leagues", StringComparison.Ordinal))
        {
            return Task.FromResult(FakeHttpHandler.Json(
                """[ { "id": "Covens", "name": "Covens" }, { "id": "Hardcore Covens", "name": "Hardcore Covens" }, { "id": "Standard", "name": "Standard" } ]"""));
        }

        var q = request.RequestUri!.Query;
        var p = EssencePrice.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var d = DivineRate.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string json = q.Contains("type=Currency", StringComparison.Ordinal)
            ? $$"""{ "core": { "primary": "chaos" }, "items": [ { "id": "div", "name": "Divine Orb" }, { "id": "vl", "name": "Vivid Crystallised Lifeforce" } ], "lines": [ { "id": "div", "primaryValue": {{d}} }, { "id": "vl", "primaryValue": 0.1 } ] }"""
            : q.Contains("type=Essence", StringComparison.Ordinal)
                ? $$"""{ "core": { "primary": "chaos" }, "items": [ { "id": "g", "name": "Deafening Essence of Greed" }, { "id": "z", "name": "Deafening Essence of Zeal" }, { "id": "h", "name": "Essence of Horror" } ], "lines": [ { "id": "g", "primaryValue": {{p}} }, { "id": "z", "primaryValue": {{p}} }, { "id": "h", "primaryValue": 40 } ] }"""
                : q.Contains("type=Oil", StringComparison.Ordinal)
                    ? """{ "core": { "primary": "chaos" }, "items": [ { "id": "go", "name": "Golden Oil" }, { "id": "so", "name": "Silver Oil" }, { "id": "co", "name": "Clear Oil" } ], "lines": [ { "id": "go", "primaryValue": 10 }, { "id": "so", "primaryValue": 2 }, { "id": "co", "primaryValue": 0.1 } ] }"""
                    : """{ "items": [], "lines": [] }""";
        return Task.FromResult(FakeHttpHandler.Json(json));
    }
}
