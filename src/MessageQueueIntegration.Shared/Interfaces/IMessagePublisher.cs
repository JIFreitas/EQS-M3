namespace MessageQueueIntegration.Shared.Interfaces;

/// <summary>
/// Interface para publicar mensagens no RabbitMQ
/// </summary>
public interface IMessagePublisher
{
    /// <summary>
    /// Publica uma mensagem na queue
    /// </summary>
    /// <param name="message">Conteúdo da mensagem</param>
    Task PublishAsync(string message);
}
