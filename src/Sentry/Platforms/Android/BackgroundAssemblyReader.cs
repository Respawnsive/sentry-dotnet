using Sentry.Android.AssemblyReader;
using Sentry.Extensibility;

namespace Sentry.Android;

/// <summary>
/// Opens the APK assembly reader on a background thread so that capturing an event never waits for it.
/// </summary>
/// <remarks>
/// Opening the reader inflates the app's assembly store, which takes seconds (and hundreds of MB) in debug builds
/// of large apps. Doing that synchronously on the first captured event froze the calling thread, e.g. inside an
/// <c>ILogger.LogError</c> call. Events captured while the reader is still loading are sent without managed debug
/// images for the modules they reference; later events get them.
/// </remarks>
internal sealed class BackgroundAssemblyReader
{
    private readonly Func<IAndroidAssemblyReader?> _factory;
    private readonly Func<IDiagnosticLogger?> _logger;
    private Task<IAndroidAssemblyReader?>? _loading;

    public BackgroundAssemblyReader(Func<IAndroidAssemblyReader?> factory, Func<IDiagnosticLogger?> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    /// <summary>
    /// Returns the reader when it is ready, or <c>null</c> while it is loading (starting the load on the first call).
    /// </summary>
    public IAndroidAssemblyReader? TryGet()
    {
        var loading = _loading;
        if (loading is null)
        {
            var started = new Task<IAndroidAssemblyReader?>(_factory, TaskCreationOptions.LongRunning);
            loading = Interlocked.CompareExchange(ref _loading, started, null) ?? started;
            if (ReferenceEquals(loading, started))
            {
                started.Start(TaskScheduler.Default);
            }
        }

        if (loading.Status == TaskStatus.RanToCompletion)
        {
            return loading.Result;
        }

        _logger()?.LogDebug("The APK assembly reader is still loading; skipping managed debug images for this module.");
        return null;
    }
}
