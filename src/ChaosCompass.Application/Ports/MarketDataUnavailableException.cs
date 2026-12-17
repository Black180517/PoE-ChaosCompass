namespace ChaosCompass.Application.Ports;

/// <summary>
/// Wird ausgelöst, wenn Marktdaten nicht abgerufen werden können (Netzwerk, HTTP-Fehler, Timeout, ungültiges JSON).
/// Die Meldung ist für Nutzer verständlich formuliert (NFR-03).
/// </summary>
public class MarketDataUnavailableException : Exception
{
    /// <summary>Erzeugt eine Ausnahme ohne Meldung.</summary>
    public MarketDataUnavailableException()
    {
    }

    /// <summary>Erzeugt eine Ausnahme mit Meldung.</summary>
    /// <param name="message">Nutzerverständliche Meldung.</param>
    public MarketDataUnavailableException(string message)
        : base(message)
    {
    }

    /// <summary>Erzeugt eine Ausnahme mit Meldung und Ursache.</summary>
    /// <param name="message">Nutzerverständliche Meldung.</param>
    /// <param name="innerException">Technische Ursache.</param>
    public MarketDataUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
