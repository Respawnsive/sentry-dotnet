using Microsoft.Extensions.Logging;
using Sentry.Extensions.Logging;
using Sentry.Infrastructure;

namespace Sentry.Uno.Internal;

/// <summary>
/// Sentry Logger Provider for <see cref="SentryLog"/>.
/// </summary>
[ProviderAlias("Sentry")]
internal sealed class SentryUnoStructuredLoggerProvider : SentryStructuredLoggerProvider
{
    public SentryUnoStructuredLoggerProvider(IHub hub)
        : this(hub, SystemClock.Clock)
    {
    }

    internal SentryUnoStructuredLoggerProvider(IHub hub, ISystemClock clock)
        : base(hub, clock)
    {
    }
}
