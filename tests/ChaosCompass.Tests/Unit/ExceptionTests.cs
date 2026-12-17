using ChaosCompass.Application.Ports;
using ChaosCompass.Application.Services;

namespace ChaosCompass.Tests.Unit;

/// <summary>Konstruktoren der eigenen Ausnahmen.</summary>
public class ExceptionTests
{
    [Fact]
    public void Ausnahmen_TragenMeldungenUndUrsache()
    {
        var inner = new InvalidOperationException("x");
        Assert.Empty(new ValidationFailedException().Errors);
        Assert.Single(new ValidationFailedException("a").Errors);
        Assert.Same(inner, new ValidationFailedException("a", inner).InnerException);
        Assert.Equal("a b", new ValidationFailedException(new[] { "a", "b" }).Message);
        Assert.NotNull(new MarketDataUnavailableException());
        Assert.Equal("m", new MarketDataUnavailableException("m").Message);
        Assert.Same(inner, new MarketDataUnavailableException("m", inner).InnerException);
    }
}
