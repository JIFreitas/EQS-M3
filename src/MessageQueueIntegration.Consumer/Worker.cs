using MessageQueueIntegration.Consumer.Services;
using MessageQueueIntegration.Shared.Configuration;
using MessageQueueIntegration.Shared.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace MessageQueueIntegration.Consumer;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly RabbitMqSettings _rabbitMqSettings;
    private readonly MongoDbService _mongoDbService;
    private IConnection? _connection;
    private IChannel? _channel;

    public Worker(
        ILogger<Worker> logger,
        RabbitMqSettings rabbitMqSettings,
        MongoDbService mongoDbService)
    {
        _logger = logger;
        _rabbitMqSettings = rabbitMqSettings;
        _mongoDbService = mongoDbService;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("ALERTA: Consumer a arrancar...");

        try
        {
            var factory = new ConnectionFactory
            {
                HostName = _rabbitMqSettings.HostName,
                Port = _rabbitMqSettings.Port,
                UserName = _rabbitMqSettings.UserName,
                Password = _rabbitMqSettings.Password
            };

            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();

            // Garantir que a queue existe
            await _channel.QueueDeclareAsync(
                queue: _rabbitMqSettings.QueueName,
                durable: _rabbitMqSettings.Durable,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            _logger.LogInformation("ALERTA: Conexão ao RabbitMQ estabelecida. A ouvir queue: {QueueName}", 
                _rabbitMqSettings.QueueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ALERTA: Erro ao conectar ao RabbitMQ");
            throw;
        }

        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_channel == null)
        {
            _logger.LogError("ALERTA: Canal RabbitMQ não está disponível");
            return;
        }

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                _logger.LogInformation("ALERTA: Mensagem recebida da queue");

                // Deserializar o envelope
                var envelope = JsonSerializer.Deserialize<MessageEnvelope>(message);

                if (envelope != null)
                {
                    // Gravar no MongoDB
                    await _mongoDbService.SaveMessageAsync(envelope);

                    // ACK da mensagem
                    await _channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false);

                    _logger.LogInformation("ALERTA: Mensagem {MessageId} processada com sucesso", 
                        envelope.MessageId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ALERTA: Erro ao processar mensagem - {ErrorMessage}", ex.Message);
                
                // NACK da mensagem (volta para a queue)
                await _channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
            }
        };

        await _channel.BasicConsumeAsync(
            queue: _rabbitMqSettings.QueueName,
            autoAck: false,
            consumer: consumer);

        _logger.LogInformation("ALERTA: A esperar mensagens...");

        // Manter o worker ativo
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("ALERTA: Consumer a encerrar...");

        if (_channel != null)
            await _channel.CloseAsync();

        if (_connection != null)
            await _connection.CloseAsync();

        await base.StopAsync(cancellationToken);
    }
}
