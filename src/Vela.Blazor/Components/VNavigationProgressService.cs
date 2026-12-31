namespace Vela.Blazor;

/// <summary>Optional scoped service for work that outlives a route change.</summary>
public sealed class VNavigationProgressService
{
    private int count;
    internal event Action? Changed;
    public bool IsBusy => Volatile.Read(ref count) != 0;

    /// <summary>Keep the indicator active until all outstanding operations have been disposed.</summary>
    public IDisposable Start()
    {
        if (Interlocked.Increment(ref count) == 1) Changed?.Invoke();
        return new Operation(this);
    }

    private void Finish()
    {
        if (Interlocked.Decrement(ref count) == 0) Changed?.Invoke();
    }

    private sealed class Operation(VNavigationProgressService owner) : IDisposable
    {
        private VNavigationProgressService? service = owner;
        public void Dispose() => Interlocked.Exchange(ref service, null)?.Finish();
    }
}
