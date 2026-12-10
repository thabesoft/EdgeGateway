namespace ThabeSoft.EdgeGateway.Events;


/// <summary>
/// 网关事件发布者
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync<TMessage>(TMessage message, CancellationToken cancellationToken = default) where TMessage : notnull, IMessage;
}
