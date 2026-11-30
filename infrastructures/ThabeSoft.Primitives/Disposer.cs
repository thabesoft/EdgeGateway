namespace ThabeSoft.Primitives;


public static class Disposer
{
    public static DelegateDisposable Create(Action action) => new(action);
    public static DelegateDisposable<TState> Create<TState>(Action<TState> action, TState state) => new(action, state);
}