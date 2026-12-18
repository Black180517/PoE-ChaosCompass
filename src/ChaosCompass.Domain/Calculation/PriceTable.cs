using ChaosCompass.Domain.Aggregation;
using ChaosCompass.Domain.Model;

namespace ChaosCompass.Domain.Calculation;

/// <summary>
/// Nachschlagetabelle für Chaos-Werte von Einzel-Items und Item-Gruppen eines Snapshots.
/// Wird einmal pro Berechnungslauf aufgebaut, damit alle Strategien im Speicher bewertet werden (ADR-05).
/// </summary>
public sealed class PriceTable
{
    private readonly Dictionary<string, decimal> _itemPrices;
    private readonly Dictionary<string, decimal> _groupValues;

    private PriceTable(Dictionary<string, decimal> itemPrices, Dictionary<string, decimal> groupValues, decimal divineChaosRate)
    {
        _itemPrices = itemPrices;
        _groupValues = groupValues;
        DivineChaosRate = divineChaosRate;
    }

    /// <summary>Wert eines Divine Orbs in Chaos Orbs.</summary>
    public decimal DivineChaosRate { get; }

    /// <summary>Leere Tabelle, wenn noch keine Marktdaten vorhanden sind.</summary>
    public static PriceTable Empty { get; } = new(new(StringComparer.OrdinalIgnoreCase), new(StringComparer.OrdinalIgnoreCase), 0);

    /// <summary>
    /// Kombiniert Marktpreise mit eigenen Preisen. Ein eigener Preis ersetzt einen Marktpreis mit gleichem Item-Namen.
    /// </summary>
    /// <param name="marketPrices">Preise eines Snapshots.</param>
    /// <param name="manualPrices">Eigene Preise.</param>
    /// <returns>Kombinierte Preisliste.</returns>
    public static List<MarketPrice> Merge(IEnumerable<MarketPrice> marketPrices, IEnumerable<ManualPrice> manualPrices)
    {
        var manual = manualPrices.Select(m => m.ToMarketPrice()).ToList();
        var overridden = new HashSet<string>(manual.Select(m => m.ItemName), StringComparer.OrdinalIgnoreCase);
        return marketPrices.Where(p => !overridden.Contains(p.ItemName)).Concat(manual).ToList();
    }

    /// <summary>
    /// Baut die Tabelle aus einem Snapshot und den definierten Item-Gruppen auf.
    /// </summary>
    /// <param name="snapshot">Letzter Marktsnapshot.</param>
    /// <param name="groups">Alle definierten Item-Gruppen.</param>
    /// <param name="manualPrices">Eigene Preise; ersetzen Marktpreise mit gleichem Namen.</param>
    /// <returns>Gefüllte Preistabelle.</returns>
    public static PriceTable Build(MarketSnapshot snapshot, IEnumerable<ItemGroup> groups, IEnumerable<ManualPrice>? manualPrices = null)
    {
        var prices = Merge(snapshot.Prices, manualPrices ?? Array.Empty<ManualPrice>());
        var items = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var price in prices)
        {
            // Bei doppelten Namen (z. B. gleiches Item in zwei Kategorien) gewinnt der erste Eintrag.
            items.TryAdd(price.ItemName, price.ChaosValue);
        }

        var groupValues = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var group in groups)
        {
            var value = GroupValueAggregator.Calculate(group, prices);
            if (value.HasValue)
            {
                groupValues[group.Name] = value.Value;
            }
        }

        return new PriceTable(items, groupValues, snapshot.DivineChaosRate);
    }

    /// <summary>
    /// Liefert den Chaos-Wert einer Position.
    /// </summary>
    /// <param name="position">Kosten- oder Ertragsposition.</param>
    /// <param name="value">Gefundener Wert pro Stück in Chaos Orbs.</param>
    /// <returns><c>true</c>, wenn ein Preis bekannt ist.</returns>
    public bool TryGetValue(StrategyPosition position, out decimal value)
    {
        var source = position.ReferenceType == ReferenceType.Group ? _groupValues : _itemPrices;
        return source.TryGetValue(position.ReferenceName, out value);
    }

    /// <summary>
    /// Liefert den Wert einer Gruppe nach Name.
    /// </summary>
    /// <param name="groupName">Name der Gruppe.</param>
    /// <returns>Gruppenwert oder <c>null</c>.</returns>
    public decimal? GetGroupValue(string groupName) =>
        _groupValues.TryGetValue(groupName, out var v) ? v : null;

    /// <summary>Alle bekannten Item-Namen, z. B. für die Autovervollständigung (REQ-10).</summary>
    public IEnumerable<string> ItemNames => _itemPrices.Keys;
}
