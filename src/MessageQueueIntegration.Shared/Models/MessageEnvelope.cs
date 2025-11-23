namespace MessageQueueIntegration.Shared.Models;

/// <summary>
/// Representa uma mensagem que será enviada através da queue
/// </summary>
public class MessageEnvelope
{
    /// <summary>
    /// ID único da mensagem (para rastreamento)
    /// </summary>
    public string MessageId { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Timestamp de quando a mensagem foi recebida pela API
    /// </summary>
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// O conteúdo JSON original enviado pelo cliente
    /// </summary>
    public string Payload { get; set; } = string.Empty;

    /// <summary>
    /// Metadata adicional sobre a mensagem
    /// </summary>
    public MessageMetadata? Metadata { get; set; }
}

/// <summary>
/// Metadata sobre a origem e processamento da mensagem
/// </summary>
public class MessageMetadata
{
    public string Source { get; set; } = "api";
    public string Version { get; set; } = "1.0";
    public string? CorrelationId { get; set; }
}
