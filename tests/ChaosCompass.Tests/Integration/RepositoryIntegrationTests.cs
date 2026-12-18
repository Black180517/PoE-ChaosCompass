using ChaosCompass.Domain.Model;
using ChaosCompass.Infrastructure.Persistence;
using ChaosCompass.Tests.TestDoubles;
using Microsoft.EntityFrameworkCore;

namespace ChaosCompass.Tests.Integration;

/// <summary>Integrationstests der EF-Core-Repositories gegen echtes SQLite (REQ-05, REQ-08, ADR-03).</summary>
public sealed class RepositoryIntegrationTests : IDisposable
{
    private readonly SqliteFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    [Trait("TC", "TC-23")]
    public void Strategie_UeberlebtNeuenKontext()
    {
        var id = 0;
        using (var db = _fixture.CreateContext())
        {
            var s = TestData.EssenceStrategy(0);
            new EfStrategyRepository(db).Add(s);
            id = s.Id;
        }

        // Neuer Kontext entspricht einem Neustart der Anwendung (AC-03.3).
        using var db2 = _fixture.CreateContext();
        var loaded = new EfStrategyRepository(db2).GetById(id);

        Assert.NotNull(loaded);
        Assert.Equal("Essence Farming", loaded!.Title);
        Assert.Equal(3, loaded.Positions.Count);
        Assert.Equal(40m, loaded.Positions.Single(p => p.ReferenceName == "Reguläre Essenzen").QuantityPerHour);
    }

    [Fact]
    [Trait("TC", "TC-24")]
    public void Strategie_UpdateErsetztPositionen_DeleteEntferntAlles()
    {
        using var db = _fixture.CreateContext();
        var repo = new EfStrategyRepository(db);
        var s = TestData.EssenceStrategy(0);
        repo.Add(s);

        var changed = repo.GetById(s.Id)!;
        changed.Title = "Geändert";
        changed.Positions = new List<StrategyPosition> { TestData.Item(PositionKind.Yield, "Golden Oil", 3) };
        repo.Update(changed);

        var reloaded = repo.GetById(s.Id)!;
        Assert.Equal("Geändert", reloaded.Title);
        Assert.Single(reloaded.Positions);
        Assert.Equal(1, db.Set<StrategyPosition>().Count());

        repo.Delete(s.Id);
        repo.Delete(12345);
        Assert.Empty(repo.GetAll());
        Assert.Equal(0, db.Set<StrategyPosition>().Count());
    }

    [Fact]
    public void Datenbank_VerhindertNegativeMengen()
    {
        using var db = _fixture.CreateContext();
        var s = TestData.EssenceStrategy(0);
        s.Positions[0].QuantityPerHour = -5;
        db.Strategies.Add(s);

        Assert.Throws<DbUpdateException>(() => db.SaveChanges());
    }

    [Fact]
    public void ItemGruppen_MitGewichtenSpeichernUndLoeschen()
    {
        using var db = _fixture.CreateContext();
        var repo = new EfItemGroupRepository(db);
        var g = new ItemGroup { Name = "Oils", Category = "Oil", Rule = AggregationRule.WeightedMean, Weights = { new GroupWeight { ItemName = "Golden Oil", Weight = 2 } } };
        repo.Add(g);

        var loaded = Assert.Single(repo.GetAll());
        Assert.Equal(2m, Assert.Single(loaded.Weights).Weight);

        repo.Delete(g.Id);
        repo.Delete(999);
        Assert.Empty(repo.GetAll());
    }

    [Fact]
    [Trait("TC", "TC-37")]
    public void ItemGruppe_UpdateErsetztGewichte_GetByIdLiefertGruppe()
    {
        int id;
        using (var db = _fixture.CreateContext())
        {
            var g = new ItemGroup { Name = "Oils", Category = "Oil", Weights = { new GroupWeight { ItemName = "Golden Oil", Weight = 2 } } };
            new EfItemGroupRepository(db).Add(g);
            id = g.Id;
        }

        using (var db = _fixture.CreateContext())
        {
            var repo = new EfItemGroupRepository(db);
            var changed = repo.GetById(id)!;
            changed.Name = "Blight Oils";
            changed.Rule = AggregationRule.WeightedMean;
            changed.Weights = new List<GroupWeight>
            {
                new() { ItemName = "Clear Oil", Weight = 4096 },
                new() { ItemName = "Golden Oil", Weight = 1 },
            };
            repo.Update(changed);
        }

        using (var db = _fixture.CreateContext())
        {
            var repo = new EfItemGroupRepository(db);
            var loaded = repo.GetById(id)!;
            Assert.Equal("Blight Oils", loaded.Name);
            Assert.Equal(AggregationRule.WeightedMean, loaded.Rule);
            Assert.Equal(2, loaded.Weights.Count);
            Assert.Equal(2, db.Set<GroupWeight>().Count());
            Assert.Null(repo.GetById(999));
        }
    }

    [Fact]
    [Trait("TC", "TC-38")]
    public void Seeder_BlightOilsGewichtet_UndAlteDatenbankWirdKorrigiert()
    {
        using (var db = _fixture.CreateContext())
        {
            DemoDataSeeder.Seed(db);
            var oils = db.ItemGroups.Include(g => g.Weights).Single(g => g.Name == DemoDataSeeder.BlightOilsGroupName);
            Assert.Equal(AggregationRule.WeightedMean, oils.Rule);
            Assert.Equal(5, oils.Weights.Count);

            // Zustand vor BUG-04 herstellen: Mittelwert ohne Gewichte
            oils.Rule = AggregationRule.Mean;
            oils.Weights.Clear();
            db.SaveChanges();
        }

        using (var db = _fixture.CreateContext())
        {
            DemoDataSeeder.Seed(db);
            var oils = db.ItemGroups.Include(g => g.Weights).Single(g => g.Name == DemoDataSeeder.BlightOilsGroupName);
            Assert.Equal(AggregationRule.WeightedMean, oils.Rule);
            Assert.Equal(16m, oils.Weights.Single(w => w.ItemName == "Crimson Oil").Weight);
            Assert.DoesNotContain(oils.Weights, w => w.ItemName == "Clear Oil");
            Assert.Equal(4, db.ItemGroups.Count());

            // Bereits korrigierte bzw. vom Nutzer angepasste Gruppe bleibt unverändert
            Assert.False(DemoDataSeeder.FixBlightOils(db));
        }
    }

    [Fact]
    [Trait("TC", "TC-45")]
    public void EigenePreise_UpsertNachName_Loeschen()
    {
        using (var db = _fixture.CreateContext())
        {
            var repo = new EfManualPriceRepository(db);
            repo.Upsert(new ManualPrice { ItemName = "Watcher's Eye", ChaosValue = 4000, Note = "alt" });
            repo.Upsert(new ManualPrice { ItemName = "WATCHER'S EYE", ChaosValue = 5000, Note = "neu" });
            repo.Upsert(new ManualPrice { ItemName = "Awakened Multistrike Support", ChaosValue = 900 });
        }

        using (var db = _fixture.CreateContext())
        {
            var repo = new EfManualPriceRepository(db);
            var all = repo.GetAll();
            Assert.Equal(2, all.Count);
            Assert.Equal("Awakened Multistrike Support", all[0].ItemName);
            Assert.Equal(5000m, all[1].ChaosValue);
            Assert.Equal("neu", all[1].Note);

            repo.Delete(all[0].Id);
            repo.Delete(999);
            Assert.Single(repo.GetAll());
        }
    }

    [Fact]
    [Trait("TC", "TC-46")]
    public void SchemaUpdater_ErgaenztFehlendeTabelle_OhneDatenZuVerlieren()
    {
        using var db = _fixture.CreateContext();
        db.ItemGroups.Add(new ItemGroup { Name = "Bestand", Category = "Oil" });
        db.SaveChanges();

        // Datenbank einer älteren Version simulieren: Tabelle für eigene Preise fehlt
        db.Database.ExecuteSqlRaw("DROP TABLE ManualPrice");

        SchemaUpdater.AddMissingTables(db);
        SchemaUpdater.AddMissingTables(db); // mehrfach aufrufbar

        new EfManualPriceRepository(db).Upsert(new ManualPrice { ItemName = "Watcher's Eye", ChaosValue = 1 });
        Assert.Single(new EfManualPriceRepository(db).GetAll());
        Assert.Equal("Bestand", db.ItemGroups.AsNoTracking().Single().Name);
    }

    [Fact]
    [Trait("TC", "TC-49")]
    public void Seeder_FearedBeispiel_NurEinmal_UeberschreibtKeineEigenenPreise()
    {
        using (var db = _fixture.CreateContext())
        {
            db.ManualPrices.Add(new ManualPrice { ItemName = "Sublime Vision", ChaosValue = 12345 });
            db.SaveChanges();
            DemoDataSeeder.Seed(db);
        }

        using (var db = _fixture.CreateContext())
        {
            var feared = db.Strategies.Include(s => s.Positions).Single(s => s.Title == FearedExample.Title);
            var costs = feared.Positions.Where(p => p.Kind == PositionKind.Cost).ToList();
            Assert.Equal(7, costs.Count);
            Assert.Equal(4.5455m, costs.Single(p => p.ReferenceName == "Cortex").QuantityPerHour);
            Assert.Equal(18.1818m, costs.Single(p => p.ReferenceName == "Awakening Fragment").QuantityPerHour);
            Assert.Equal(5.3636m, feared.Positions.Single(p => p.ReferenceName == "The Maven's Writ").QuantityPerHour);
            Assert.Equal(12345m, db.ManualPrices.Single(p => p.ItemName == "Sublime Vision").ChaosValue);
            Assert.Equal(1500m, db.ManualPrices.Single(p => p.ItemName == "Watcher's Eye (ilvl 87)").ChaosValue);

            // Vom Nutzer gelöscht: wird beim nächsten Start nicht wieder angelegt
            db.Strategies.Remove(feared);
            db.SaveChanges();
            Assert.False(DemoDataSeeder.AddFearedExampleOnce(db));
            Assert.False(db.Strategies.Any(s => s.Title == FearedExample.Title));
        }
    }

    [Fact]
    [Trait("TC", "TC-25")]
    public void Snapshot_MitHistorie_GetLatestLiefertNeuesten()
    {
        int strategyId, groupId;
        using (var db = _fixture.CreateContext())
        {
            var s = TestData.EssenceStrategy(0);
            new EfStrategyRepository(db).Add(s);
            var g = TestData.RegularEssences();
            new EfItemGroupRepository(db).Add(g);
            strategyId = s.Id;
            groupId = g.Id;

            var repo = new EfMarketSnapshotRepository(db);
            for (var i = 0; i < 2; i++)
            {
                var snap = TestData.Snapshot(200 + i);
                snap.TimestampUtc = new DateTime(2026, 12, 1 + i, 0, 0, 0, DateTimeKind.Utc);
                repo.AddWithHistory(
                    snap,
                    new[] { new ProfitHistoryEntry { StrategyId = strategyId, TimestampUtc = snap.TimestampUtc, NetChaos = 100 + i } },
                    new[] { new GroupValueHistoryEntry { ItemGroupId = groupId, TimestampUtc = snap.TimestampUtc, ValueChaos = 3 + i } });
            }
        }

        using var db2 = _fixture.CreateContext();
        var repo2 = new EfMarketSnapshotRepository(db2);
        var latest = repo2.GetLatest()!;

        Assert.Equal(201m, latest.DivineChaosRate);
        Assert.Equal(8, latest.Prices.Count);
        Assert.Equal(new[] { 100m, 101m }, repo2.GetProfitHistory(strategyId).Select(p => p.NetChaos));
        Assert.Equal(new[] { 3m, 4m }, repo2.GetGroupHistory(groupId).Select(p => p.ValueChaos));
    }
}
