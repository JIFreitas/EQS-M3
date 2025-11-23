using MessageQueueIntegration.Consumer;
using MessageQueueIntegration.Consumer.Services;
using MessageQueueIntegration.Shared.Configuration;
using Serilog;
using DotNetEnv;

// Carregar variáveis de ambiente do ficheiro .env
Env.Load("../../../.env");

// Configurar Serilog com settings do .env
var loggingSettings = new LoggingSettings();
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        loggingSettings.FilePath.Replace("app-", "consumer-"), 
        rollingInterval: Enum.Parse<RollingInterval>(loggingSettings.RollingInterval))
    .CreateLogger();

try
{
    Log.Information("ALERTA: Consumer a arrancar...");

    var builder = Host.CreateApplicationBuilder(args);

    // Configurar Serilog
    builder.Services.AddSerilog();

    // Configurar settings (vêm do .env automaticamente)
    builder.Services.AddSingleton(new RabbitMqSettings());
    builder.Services.AddSingleton(new MongoDbSettings());
    builder.Services.AddSingleton(new LoggingSettings());

    // Adicionar serviços
    builder.Services.AddSingleton<MongoDbService>();
    builder.Services.AddHostedService<Worker>();

    var host = builder.Build();
    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "ALERTA: Consumer falhou ao iniciar");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
