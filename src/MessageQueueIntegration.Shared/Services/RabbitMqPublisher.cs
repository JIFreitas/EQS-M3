using MessageQueueIntegration.Shared.Configuration;
using MessageQueueIntegration.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Text;

namespace MessageQueueIntegration.Shared.Services;

/// <summary>
/// Serviço para publicar mensagens no RabbitMQ
/// </summary>
public class RabbitMqPublisher : IMessagePublisher, IDisposable
{
    private readonly RabbitMqSettings _settings;
    private readonly ILogger<RabbitMqPublisher> _logger;
    private IConnection? _connection;
    private IChannel? _channel;
    private readonly SemaphoreSlim _connectionLock = new(1, 1);

    public RabbitMqPublisher(
        RabbitMqSettings settings,
        ILogger<RabbitMqPublisher> logger)
    {
        _settings = settings;
        _logger = logger;
    }

    private async Task EnsureConnectionAsync()
    {
        if (_connection != null && _connection.IsOpen)
            return;

        await _connectionLock.WaitAsync();
        try
        {
            if (_connection != null && _connection.IsOpen)
                return;

            _logger.LogInformation("ALERTA: A conectar ao RabbitMQ em {HostName}:{Port}...", 
                _settings.HostName, _settings.Port);

            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();

            // Declarar exchange e queue
            await _channel.ExchangeDeclareAsync(
                exchange: _settings.ExchangeName,
                type: ExchangeType.Direct,
                durable: _settings.Durable);

            await _channel.QueueDeclareAsync(
                queue: _settings.QueueName,
                durable: _settings.Durable,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            await _channel.QueueBindAsync(
                queue: _settings.QueueName,
                exchange: _settings.ExchangeName,
                routingKey: _settings.RoutingKey);

            _logger.LogInformation("ALERTA: Ligação ao RabbitMQ estabelecida com sucesso!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ALERTA: Erro ao conectar ao RabbitMQ - {ErrorMessage}", ex.Message);
            throw;
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    public async Task PublishAsync(string message)
    {
        await EnsureConnectionAsync();

        if (_channel == null)
            throw new InvalidOperationException("ALERTA: O canal RabbitMQ não está disponível");

        try
        {
            var body = Encoding.UTF8.GetBytes(message);

            await _channel.BasicPublishAsync(
                exchange: _settings.ExchangeName,
                routingKey: _settings.RoutingKey,
                body: body);

            _logger.LogInformation("ALERTA: Mensagem publicada com sucesso no RabbitMQ - Queue: {QueueName}", _settings.QueueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ALERTA: Erro ao publicar mensagem no RabbitMQ - {ErrorMessage}", ex.Message);
            throw;
        }
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        _connectionLock.Dispose();
        _logger.LogInformation("ALERTA: Ligação com RabbitMQ encerrada");
    }
}
