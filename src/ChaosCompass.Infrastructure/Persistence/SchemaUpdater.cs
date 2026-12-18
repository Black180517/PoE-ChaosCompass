using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace ChaosCompass.Infrastructure.Persistence;

/// <summary>
/// Ergänzt in einer bestehenden Datenbank Tabellen und Indizes, die in einer neueren Version hinzugekommen sind
/// (z. B. "ManualPrice"). <c>EnsureCreated</c> legt nur komplett neue Datenbanken an; vorhandene Tabellen
/// und Daten bleiben hier unverändert.
/// </summary>
public static partial class SchemaUpdater
{
    /// <summary>
    /// Führt das Erstellungsskript des Modells mit "IF NOT EXISTS" aus.
    /// </summary>
    /// <param name="db">Datenbankkontext.</param>
    public static void AddMissingTables(AppDbContext db)
    {
        var script = db.Database.GenerateCreateScript();
        foreach (var statement in script.Split(";", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var safe = CreateStatement().Replace(statement, "CREATE $1 IF NOT EXISTS ");
            if (safe.StartsWith("CREATE", StringComparison.Ordinal))
            {
                db.Database.ExecuteSqlRaw(safe);
            }
        }
    }

    [GeneratedRegex(@"^CREATE\s+(TABLE|UNIQUE INDEX|INDEX)\s+", RegexOptions.CultureInvariant)]
    private static partial Regex CreateStatement();
}
