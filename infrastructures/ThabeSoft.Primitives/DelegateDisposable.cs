namespace ThabeSoft.Primitives;


public sealed class DelegateDisposable : IDisposable
{
    private readonly DisposeFlag _flag = new();
    private Action? _action;


    public DelegateDisposable(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        _action = action;
    }

    public void Dispose()
    {
        if (_flag.TryMarkDisposed())
        {
            _action?.Invoke();
            _action = null;
        }
    }
}


public sealed class DelegateDisposable<TState> : IDisposable
{
    private readonly DisposeFlag _flag = new();
    private readonly TState _state;
    private Action<TState>? _action;


    public DelegateDisposable(Action<TState> action, TState state)
    {
        ArgumentNullException.ThrowIfNull(action);

        _action = action;
        _state = state;
    }

    public void Dispose()
    {
        if (_flag.TryMarkDisposed())
        {
            _action?.Invoke(_state);
            _action = null;
        }
    }
}