# Sistema de Integração com Message Queue

Sistema de processamento assíncrono de mensagens utilizando RabbitMQ, .NET 8 e MongoDB.

## Descrição

Este projeto demonstra uma arquitetura orientada a eventos onde uma API REST recebe mensagens, envia-as para uma fila RabbitMQ, e um serviço consumidor processa-as e guarda-as em MongoDB.

## Tecnologias

- **.NET 8** - API REST e serviço consumidor
- **RabbitMQ** - Sistema de filas de mensagens
- **MongoDB** - Base de dados NoSQL
- **Docker** - Containerização dos serviços
- **Serilog** - Logging estruturado

## Estrutura do Projeto

```
src/
├── MessageQueueIntegration.Api/        # API REST
├── MessageQueueIntegration.Consumer/   # Serviço consumidor
└── MessageQueueIntegration.Shared/     # Código partilhado
```

## Pré-requisitos

- .NET 8 SDK
- Docker Desktop

## Como Executar

### 1. Iniciar os serviços Docker (RabbitMQ e MongoDB)

```powershell
cd docker
docker-compose up -d
```

### 2. Configurar variáveis de ambiente

Crie um ficheiro `.env` na raiz do projeto com base no ficheiro ".env.example"

### 3. Executar a API

```powershell
cd src/MessageQueueIntegration.Api
dotnet run
```

A API estará disponível em: `http://localhost:5000`

### 4. Executar o Consumidor

Abra outro terminal:

```powershell
cd src/MessageQueueIntegration.Consumer
dotnet run
```

## Utilização

### Enviar uma mensagem

```bash
POST http://localhost:5000/api/messages
Content-Type: application/json

{
  "content": "Teste de mensagem",
  "priority": "High"
}
```

### Verificar serviços

- **RabbitMQ Management**: http://localhost:15672 (admin/admin123)
- **MongoDB**: Conectar via MongoDB Compass em `mongodb://admin:admin123@localhost:27017`

## Fluxo de Funcionamento

1. Cliente envia dados para a API via HTTP POST
2. API publica a mensagem na fila RabbitMQ
3. Consumidor retira a mensagem da fila
4. Consumidor processa e guarda a mensagem em MongoDB
5. Logs são registados em todos os passos

## Autor

João Freitas Nº 25392 - Mestrado em Engenharia Informática (IPVC)

## Licença

Projeto Académico - UC: Engenharia e Qualidade de Software
