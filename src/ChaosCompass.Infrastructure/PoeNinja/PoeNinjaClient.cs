using System.Net;
using System.Text.Json;
using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Model;
using Microsoft.Extensions.Options;

namespace ChaosCompass.Infrastructure.PoeNinja;

/// <summary>
/// Ruft Marktpreise von poe.ninja ab (REQ-01, REQ-02, ADR-04).
/// Alle technischen Fehler werden in <see cref="MarketDataUnavailableException"/> mit verständlicher Meldung übersetzt.
/// Es werden ausschließlich lesende Anfragen ohne Nutzerdaten gesendet (NFR-06).
/// </summary>
public class PoeNinjaClient : IMarketDataSource
{
    private readonly HttpClient _http;
    private readonly PoeNinjaOptions _options;

    /// <summary>Erzeugt den Client.</summary>
    /// <param name="http">Konfigurierter HttpClient (BaseAddress, Timeout).</param>
    /// <param name="options">poe.ninja-Konfiguration.</param>
    public PoeNinjaClient(HttpClient http, IOptions<PoeNinjaOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<MarketSnapshot> FetchAsync(string league, CancellationToken cancellationToken)
    {
        // Reihenfolge = Vorrang bei gleichem Item-Namen: Exchange vor Stash-Items vor alter Währungsübersicht.
        var requests = _options.ItemTypes.Select(t => (Path: BuildPath(_options.ItemPath, league, t), Type: t, Parse: (Func<string, string, List<MarketPrice>>)PoeNinjaParser.ParseExchange))
            .Concat(_options.StashItemTypes.Select(t => (Path: BuildPath(_options.StashItemPath, league, t), Type: t, Parse: (Func<string, string, List<MarketPrice>>)PoeNinjaParser.ParseStashItems)))
            .Concat(_options.CurrencyTypes.Select(t => (Path: BuildPath(_options.CurrencyPath, league, t), Type: t, Parse: (Func<string, string, List<MarketPrice>>)PoeNinjaParser.ParseCurrency)))
            .ToList();

        try
        {
            var responses = await Task.WhenAll(requests.Select(r => GetStringAsync(r.Path, cancellationToken))).ConfigureAwait(false);

            var prices = new List<MarketPrice>
            {
                new() { ItemName = PoeNinjaParser.ChaosOrbName, Category = "Currency", ChaosValue = 1m },
            };
            for (var i = 0; i < requests.Count; i++)
            {
                prices.AddRange(requests[i].Parse(responses[i], requests[i].Type));
            }

            prices = prices.DistinctBy(p => p.ItemName, StringComparer.OrdinalIgnoreCase).ToList();

            if (prices.Count <= 1)
            {
                throw new MarketDataUnavailableException($"poe.ninja hat für die League \"{league}\" keine Preise geliefert. Ist der League-Name korrekt?");
            }

            return new MarketSnapshot
            {
                League = league,
                DivineChaosRate = PoeNinjaParser.ExtractDivineRate(prices),
                Prices = prices,
            };
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new MarketDataUnavailableException($"poe.ninja hat nicht innerhalb von {_options.TimeoutSeconds} Sekunden geantwortet.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new MarketDataUnavailableException(DescribeHttpError(ex), ex);
        }
        catch (JsonException ex)
        {
            throw new MarketDataUnavailableException("Die Antwort von poe.ninja hat ein unerwartetes Format.", ex);
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetLeaguesAsync(CancellationToken cancellationToken)
    {
        try
        {
            var json = await GetStringAsync(_options.LeaguesPath, cancellationToken).ConfigureAwait(false);
            return PoeNinjaParser.ParseLeagues(json);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new MarketDataUnavailableException($"poe.ninja hat nicht innerhalb von {_options.TimeoutSeconds} Sekunden geantwortet.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new MarketDataUnavailableException(DescribeHttpError(ex), ex);
        }
        catch (JsonException ex)
        {
            throw new MarketDataUnavailableException("Die League-Liste von poe.ninja hat ein unerwartetes Format.", ex);
        }
    }

    private static string BuildPath(string template, string league, string type) =>
        template.Replace("{league}", Uri.EscapeDataString(league), StringComparison.Ordinal)
                .Replace("{type}", Uri.EscapeDataString(type), StringComparison.Ordinal);

    private static string DescribeHttpError(HttpRequestException ex) => ex.StatusCode switch
    {
        HttpStatusCode.TooManyRequests => "poe.ninja meldet zu viele Anfragen (HTTP 429). Bitte in einigen Minuten erneut versuchen.",
        HttpStatusCode.ServiceUnavailable => "poe.ninja ist momentan überlastet (HTTP 503).",
        HttpStatusCode.NotFound => "poe.ninja kennt diese League oder diesen Endpunkt nicht (HTTP 404).",
        null => "poe.ninja ist nicht erreichbar. Bitte Internetverbindung prüfen.",
        _ => $"poe.ninja hat mit einem Fehler geantwortet (HTTP {(int)ex.StatusCode}).",
    };

    private async Task<string> GetStringAsync(string path, CancellationToken cancellationToken)
    {
        using var response = await _http.GetAsync(new Uri(path, UriKind.Relative), cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"HTTP {(int)response.StatusCode}", null, response.StatusCode);
        }

        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }
}
