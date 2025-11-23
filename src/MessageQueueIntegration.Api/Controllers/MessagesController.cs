using MessageQueueIntegration.Shared.Interfaces;
using MessageQueueIntegration.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace MessageQueueIntegration.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(
        IMessagePublisher messagePublisher,
        ILogger<MessagesController> logger)
    {
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    /// <summary>
    /// Recebe uma mensagem JSON e publica na queue para processamento assíncrono
    /// </summary>
    /// <param name="payload">Qualquer JSON válido</param>
    /// <returns>202 Accepted</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PostMessage([FromBody] JsonElement payload)
    {
        try
        {
            _logger.LogInformation("ALERTA: Chegou uma nova mensagem!");

            // Criar envelope da mensagem
            var envelope = new MessageEnvelope
            {
                MessageId = Guid.NewGuid().ToString(),
                ReceivedAt = DateTime.UtcNow,
                Payload = payload.GetRawText(),
                Metadata = new MessageMetadata
                {
                    Source = "api",
                    Version = "1.0",
                    CorrelationId = HttpContext.TraceIdentifier
                }
            };

            // Serializar e publicar na queue
            var message = JsonSerializer.Serialize(envelope);
            await _messagePublisher.PublishAsync(message);

            _logger.LogInformation("ALERTA: Mensagem {MessageId} publicada com sucesso no RabbitMQ", envelope.MessageId);

            return Accepted(new
            {
                messageId = envelope.MessageId,
                status = "accepted",
                message = "Mensagem recebida e enviada para ser processada"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ALERTA: Erro ao processar mensagem - {ErrorMessage}", ex.Message);
            return StatusCode(500, new
            {
                erro = "Erro interno ao processar a mensagem",
                detalhes = ex.Message
            });
        }
    }

    /// <summary>
    /// Health check do endpoint
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            estado = "saudavel",
            timestamp = DateTime.UtcNow,
            servico = "MessageQueueIntegration.Api"
        });
    }
}
