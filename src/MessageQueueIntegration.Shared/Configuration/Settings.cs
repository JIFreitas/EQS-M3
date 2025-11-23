namespace MessageQueueIntegration.Shared.Configuration;

/// <summary>
/// Configurações do RabbitMQ
/// Lê primeiro das variáveis de ambiente (.env), depois dos defaults
/// </summary>
public class RabbitMqSettings
{
    public string HostName { get; set; } = Environment.GetEnvironmentVariable("RABBITMQ_HOSTNAME") ?? "localhost";
    public int Port { get; set; } = int.TryParse(Environment.GetEnvironmentVariable("RABBITMQ_PORT"), out var port) ? port : 5672;
    public string UserName { get; set; } = Environment.GetEnvironmentVariable("RABBITMQ_USERNAME") ?? "admin";
    public string Password { get; set; } = Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? "admin123";
    public string QueueName { get; set; } = Environment.GetEnvironmentVariable("RABBITMQ_QUEUE_NAME") ?? "messages.incoming";
    public string ExchangeName { get; set; } = Environment.GetEnvironmentVariable("RABBITMQ_EXCHANGE_NAME") ?? "messages.exchange";
    public string RoutingKey { get; set; } = Environment.GetEnvironmentVariable("RABBITMQ_ROUTING_KEY") ?? "message.incoming";
    public bool Durable { get; set; } = bool.TryParse(Environment.GetEnvironmentVariable("RABBITMQ_DURABLE"), out var durable) ? durable : true;
}

/// <summary>
/// Configurações do MongoDB  
/// Lê primeiro das variáveis de ambiente (.env), depois dos defaults
/// </summary>
public class MongoDbSettings
{
    public string ConnectionString { get; set; } = Environment.GetEnvironmentVariable("MONGODB_CONNECTION_STRING") ?? "mongodb://admin:admin123@localhost:27017";
    public string DatabaseName { get; set; } = Environment.GetEnvironmentVariable("MONGODB_DATABASE") ?? "messagequeue";
    public string CollectionName { get; set; } = Environment.GetEnvironmentVariable("MONGODB_COLLECTION") ?? "messages";
}

/// <summary>
/// Configurações da API
/// Lê primeiro das variáveis de ambiente (.env), depois dos defaults
/// </summary>
public class ApiSettings
{
    public int Port { get; set; } = int.TryParse(System.Environment.GetEnvironmentVariable("API_PORT"), out var port) ? port : 5007;
    public string Urls { get; set; } = System.Environment.GetEnvironmentVariable("API_URLS") ?? "http://localhost:5007";
    public string Environment { get; set; } = System.Environment.GetEnvironmentVariable("API_ENVIRONMENT") ?? "Development";
    public string AllowedHosts { get; set; } = System.Environment.GetEnvironmentVariable("API_ALLOWED_HOSTS") ?? "*";
}

/// <summary>
/// Configurações de Logging (Serilog)
/// Lê primeiro das variáveis de ambiente (.env), depois dos defaults
/// </summary>
public class LoggingSettings
{
    public string MinimumLevel { get; set; } = Environment.GetEnvironmentVariable("SERILOG_MINIMUMLEVEL") ?? "Information";
    public bool WriteToConsole { get; set; } = bool.TryParse(Environment.GetEnvironmentVariable("SERILOG_WRITETOCONSOLE"), out var console) ? console : true;
    public bool WriteToFile { get; set; } = bool.TryParse(Environment.GetEnvironmentVariable("SERILOG_WRITETOFILE"), out var file) ? file : true;
    public string FilePath { get; set; } = Environment.GetEnvironmentVariable("SERILOG_FILEPATH") ?? "logs/app-.log";
    public string RollingInterval { get; set; } = Environment.GetEnvironmentVariable("SERILOG_ROLLINGINTERVAL") ?? "Day";
}

/// <summary>
/// Configurações de CORS
/// Lê primeiro das variáveis de ambiente (.env), depois dos defaults
/// </summary>
public class CorsSettings
{
    public bool AllowAnyOrigin { get; set; } = bool.TryParse(Environment.GetEnvironmentVariable("CORS_ALLOW_ANY_ORIGIN"), out var allow) ? allow : true;
    public string[] AllowedOrigins { get; set; } = 
        Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS")?.Split(',', StringSplitOptions.RemoveEmptyEntries) 
        ?? new[] { "http://localhost:3000", "http://localhost:4200" };
}

/// <summary>
/// Configurações de Health Checks
/// Lê primeiro das variáveis de ambiente (.env), depois dos defaults
/// </summary>
public class HealthCheckSettings
{
    public bool Enabled { get; set; } = bool.TryParse(Environment.GetEnvironmentVariable("HEALTHCHECK_ENABLED"), out var enabled) ? enabled : true;
}
