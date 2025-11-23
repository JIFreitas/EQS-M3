using MessageQueueIntegration.Shared.Configuration;
using MessageQueueIntegration.Shared.Models;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MessageQueueIntegration.Consumer.Services;

/// <summary>
/// Serviço para gravar mensagens no MongoDB
/// </summary>
public class MongoDbService
{
    private readonly IMongoCollection<BsonDocument> _collection;
    private readonly ILogger<MongoDbService> _logger;

    public MongoDbService(
        MongoDbSettings settings,
        ILogger<MongoDbService> logger)
    {
        _logger = logger;

        _logger.LogInformation("ALERTA: A conectar ao MongoDB em {ConnectionString}...", 
            settings.ConnectionString);

        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);
        _collection = database.GetCollection<BsonDocument>(settings.CollectionName);

        _logger.LogInformation("ALERTA: A conectar ao MongoDB com sucesso!");
    }

    public async Task SaveMessageAsync(MessageEnvelope envelope)
    {
        try
        {
            var document = new BsonDocument
            {
                { "messageId", envelope.MessageId },
                { "receivedAt", envelope.ReceivedAt },
                { "payload", BsonDocument.Parse(envelope.Payload) },
                { "metadata", new BsonDocument
                    {
                        { "source", envelope.Metadata?.Source ?? "unknown" },
                        { "version", envelope.Metadata?.Version ?? "1.0" },
                        { "correlationId", envelope.Metadata?.CorrelationId ?? "" }
                    }
                },
                { "processedAt", DateTime.UtcNow }
            };

            await _collection.InsertOneAsync(document);

            _logger.LogInformation("ALERTA: Mensagem {MessageId} guardada no MongoDB com sucesso!", envelope.MessageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ALERTA: Erro ao gravar mensagem {MessageId} no MongoDB - {ErrorMessage}", envelope.MessageId, ex.Message);
            throw;
        }
    }
}
