using MessageQueueIntegration.Shared.Configuration;
using MessageQueueIntegration.Shared.Interfaces;
using MessageQueueIntegration.Shared.Services;
using Serilog;
using DotNetEnv;

// Carregar variáveis de ambiente do ficheiro .env
Env.Load("../../../.env");

var builder = WebApplication.CreateBuilder(args);

// Carregar e configurar Logging Settings
var loggingSettings = new LoggingSettings();
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        loggingSettings.FilePath,
        rollingInterval: Enum.Parse<RollingInterval>(loggingSettings.RollingInterval))
    .CreateLogger();

builder.Host.UseSerilog();

// Configurar settings (vêm do .env automaticamente)
builder.Services.AddSingleton(new RabbitMqSettings());
builder.Services.AddSingleton(new MongoDbSettings());
builder.Services.AddSingleton(new ApiSettings());
builder.Services.AddSingleton(new LoggingSettings());
builder.Services.AddSingleton(new CorsSettings());
builder.Services.AddSingleton(new HealthCheckSettings());

// Adicionar serviços
builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configurar CORS se necessário
var corsSettings = new CorsSettings();
if (corsSettings.AllowAnyOrigin)
{
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });
}

var app = builder.Build();

app.UseSerilogRequestLogging();

// Usar CORS se configurado
if (corsSettings.AllowAnyOrigin)
{
    app.UseCors();
}

app.MapControllers();

// Health check endpoint
var healthCheckSettings = new HealthCheckSettings();
if (healthCheckSettings.Enabled)
{
    app.MapGet("/health", () => Results.Ok(new 
    { 
        estado = "Funcional", 
        timestamp = DateTime.UtcNow,
        ambiente = System.Environment.GetEnvironmentVariable("API_ENVIRONMENT") ?? "Development"
    }));
}

var apiSettings = new ApiSettings();
Log.Information("ALERTA: API iniciada com sucesso em {Environment}!", apiSettings.Environment);

app.Run();