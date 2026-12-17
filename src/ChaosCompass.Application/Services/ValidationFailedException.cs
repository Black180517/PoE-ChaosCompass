namespace ChaosCompass.Application.Services;

/// <summary>
/// Wird ausgelöst, wenn Eingaben die Validierung nicht bestehen (AC-03.2).
/// </summary>
public class ValidationFailedException : Exception
{
    /// <summary>Erzeugt eine Ausnahme ohne Fehlerliste.</summary>
    public ValidationFailedException()
    {
        Errors = Array.Empty<string>();
    }

    /// <summary>Erzeugt eine Ausnahme mit einer Meldung.</summary>
    /// <param name="message">Fehlermeldung.</param>
    public ValidationFailedException(string message)
        : base(message)
    {
        Errors = new[] { message };
    }

    /// <summary>Erzeugt eine Ausnahme mit Meldung und Ursache.</summary>
    /// <param name="message">Fehlermeldung.</param>
    /// <param name="innerException">Ursache.</param>
    public ValidationFailedException(string message, Exception innerException)
        : base(message, innerException)
    {
        Errors = new[] { message };
    }

    /// <summary>Erzeugt eine Ausnahme mit allen Validierungsfehlern.</summary>
    /// <param name="errors">Fehlermeldungen.</param>
    public ValidationFailedException(IReadOnlyList<string> errors)
        : base(string.Join(" ", errors))
    {
        Errors = errors;
    }

    /// <summary>Alle Validierungsfehler.</summary>
    public IReadOnlyList<string> Errors { get; }
}
