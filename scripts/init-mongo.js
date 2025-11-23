// Script de inicialização do MongoDB
// Este script cria a base de dados e a collection para as mensagens

db = db.getSiblingDB('messagequeue');

// Criar a collection 'messages'
db.createCollection('messages', {
    validator: {
        $jsonSchema: {
            bsonType: "object",
            required: ["payload", "receivedAt"],
            properties: {
                payload: {
                    bsonType: "object",
                    description: "O JSON recebido da API"
                },
                receivedAt: {
                    bsonType: "date",
                    description: "Timestamp de quando a mensagem foi recebida"
                },
                metadata: {
                    bsonType: "object",
                    description: "Metadados adicionais sobre a mensagem"
                }
            }
        }
    }
});

// Criar índice para melhor performance nas queries
db.messages.createIndex({ "receivedAt": -1 });

print("✅ Base de dados 'messagequeue' inicializada com sucesso!");
print("✅ Collection 'messages' criada!");
