using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Aggregation;
using ChaosCompass.Domain.Calculation;
using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Services;

/// <summary>
/// Steuert den Abruf neuer Marktdaten, deren Speicherung und die Historisierung (US-01, US-06, ADR-04).
/// </summary>
public class MarketDataService
{
    private readonly IMarketDataSource _source;
    private readonly IMarketSnapshotRepository _snapshots;
    private readonly IStrategyRepository _strategies;
    private readonly IItemGroupRepository _groups;
    private readonly IManualPriceRepository _manualPrices;
    private readonly TimeProvider _clock;

    /// <summary>Erzeugt den Service.</summary>
    /// <param name="source">Externe Datenquelle.</param>
    /// <param name="snapshots">Snapshot-Repository.</param>
    /// <param name="strategies">Strategie-Repository.</param>
    /// <param name="groups">Gruppen-Repository.</param>
    /// <param name="manualPrices">Eigene Preise (fließen in die Historie ein).</param>
    /// <param name="clock">Zeitquelle (in Tests austauschbar).</param>
    public MarketDataService(
        IMarketDataSource source,
        IMarketSnapshotRepository snapshots,
        IStrategyRepository strategies,
        IItemGroupRepository groups,
        IManualPriceRepository manualPrices,
        TimeProvider clock)
    {
        _source = source;
        _snapshots = snapshots;
        _strategies = strategies;
        _groups = groups;
        _manualPrices = manualPrices;
        _clock = clock;
    }

    /// <summary>Zeitpunkt des letzten gespeicherten Snapshots.</summary>
    /// <returns>Zeitpunkt in UTC oder <c>null</c>.</returns>
    public DateTime? GetLatestSnapshotTime() => _snapshots.GetLatest()?.TimestampUtc;

    /// <summary>
    /// Liefert die aktiven Leagues für die Auswahlliste (AC-01.1).
    /// Ist poe.ninja nicht erreichbar, wird eine leere Liste geliefert und die Oberfläche
    /// fällt auf die freie Eingabe zurück (NFR-03).
    /// </summary>
    /// <param name="cancellationToken">Abbruch-Token.</param>
    /// <returns>League-Namen oder eine leere Liste.</returns>
    public async Task<IReadOnlyList<string>> GetLeaguesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _source.GetLeaguesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (MarketDataUnavailableException)
        {
            return Array.Empty<string>();
        }
    }

    /// <summary>
    /// Wählt die vorausgewählte League: die League des letzten Snapshots, sonst die konfigurierte Standard-League,
    /// sonst die erste aktive League.
    /// </summary>
    /// <param name="leagues">Aktive Leagues (darf leer sein).</param>
    /// <param name="defaultLeague">Konfigurierte Standard-League.</param>
    /// <returns>Vorauszuwählender League-Name.</returns>
    public string ChooseLeague(IReadOnlyList<string> leagues, string defaultLeague)
    {
        var last = _snapshots.GetLatest()?.League;
        if (leagues.Count == 0)
        {
            return string.IsNullOrWhiteSpace(last) ? defaultLeague : last;
        }

        return leagues.FirstOrDefault(l => string.Equals(l, last, StringComparison.OrdinalIgnoreCase))
            ?? leagues.FirstOrDefault(l => string.Equals(l, defaultLeague, StringComparison.OrdinalIgnoreCase))
            ?? leagues[0];
    }

    /// <summary>
    /// Ruft neue Marktdaten ab. Bei Erfolg werden Snapshot, Gruppenwerte und Strategie-Profite historisiert.
    /// Bei einem Fehler wird nichts gespeichert und mit dem letzten Snapshot weitergearbeitet.
    /// Diese Methode wirft keine Ausnahmen wegen nicht erreichbarer Marktdaten (NFR-03).
    /// </summary>
    /// <param name="league">League-Name.</param>
    /// <param name="cancellationToken">Abbruch-Token.</param>
    /// <returns>Ergebnis mit Meldung für die UI.</returns>
    public async Task<RefreshResult> RefreshAsync(string league, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(league))
        {
            return Failure("Bitte eine League auswählen oder eingeben.");
        }

        MarketSnapshot snapshot;
        try
        {
            snapshot = await _source.FetchAsync(league.Trim(), cancellationToken).ConfigureAwait(false);
        }
        catch (MarketDataUnavailableException ex)
        {
            return Failure(ex.Message);
        }

        snapshot.League = league.Trim();
        snapshot.TimestampUtc = _clock.GetUtcNow().UtcDateTime;

        var groups = _groups.GetAll();
        var manual = _manualPrices.GetAll();
        var priceTable = PriceTable.Build(snapshot, groups, manual);
        var allPrices = PriceTable.Merge(snapshot.Prices, manual);

        var profits = _strategies.GetAll()
            .Select(s => (Strategy: s, Profit: ProfitCalculator.Calculate(s, priceTable)))
            .Select(x => new ProfitHistoryEntry
            {
                StrategyId = x.Strategy.Id,
                TimestampUtc = snapshot.TimestampUtc,
                NetChaos = x.Profit.NetChaos,
                NetDivine = x.Profit.NetDivine,
            })
            .ToList();

        var groupValues = groups
            .Select(g => (Group: g, Value: GroupValueAggregator.Calculate(g, allPrices)))
            .Where(x => x.Value.HasValue)
            .Select(x => new GroupValueHistoryEntry
            {
                ItemGroupId = x.Group.Id,
                TimestampUtc = snapshot.TimestampUtc,
                ValueChaos = x.Value!.Value,
            })
            .ToList();

        _snapshots.AddWithHistory(snapshot, profits, groupValues);

        return new RefreshResult(
            true,
            $"{snapshot.Prices.Count} Preise für \"{snapshot.League}\" geladen (1 Divine = {CurrencyFormat.Format(snapshot.DivineChaosRate)} Chaos).",
            snapshot.TimestampUtc);
    }

    private RefreshResult Failure(string reason)
    {
        var last = _snapshots.GetLatest();
        var fallback = last is null
            ? " Es sind noch keine gespeicherten Marktdaten vorhanden."
            : $" Es wird mit den gespeicherten Daten vom {last.TimestampUtc.ToLocalTime():dd.MM.yyyy HH:mm} weitergearbeitet.";
        return new RefreshResult(false, reason + fallback, last?.TimestampUtc);
    }
}
