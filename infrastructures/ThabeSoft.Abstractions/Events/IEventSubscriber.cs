namespace ThabeSoft.EdgeGateway.Events;


/// <summary>
/// 网关事件订阅者
/// </summary>
public interface IEventSubscriber
{
    IDisposable Subscribe<TEvent>(Func<TEvent, CancellationToken, ValueTask> handler) where TEvent : IMessage;
}
