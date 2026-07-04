using PedidosApp.API.Entities;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace PedidosApp.API.Messages;

public class RabbitMQMessage(IConfiguration configuration) {

    public async Task PublishAsync(Pedido pedido) {

        var host = configuration["RabbitMQ:Host"];
        var user = configuration["RabbitMQ:User"];
        var pass = configuration["RabbitMQ:Pass"];
        var queue = configuration["RabbitMQ:Queue"];

        var factory = new ConnectionFactory {

            HostName = host!,
            UserName = user!,
            Password = pass!
        };

        await using var connection = await factory.CreateConnectionAsync();

        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
            );

        var json = JsonSerializer.Serialize(pedido, new JsonSerializerOptions { WriteIndented = true });

        var body = Encoding.UTF8.GetBytes(json);

        var properties = new BasicProperties {

            Persistent = true,
            ContentType = "application/json",
        };

        await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: queue!,
                mandatory: false,
                basicProperties: properties,
                body: body
            );
    }
}
