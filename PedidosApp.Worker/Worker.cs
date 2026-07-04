using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace PedidosApp.Worker;

public class Worker(
        ILogger<Worker> logger,
        IConfiguration configuration) : BackgroundService {
    private IConnection? _connection;
    private IChannel? _channel;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
        var host = configuration["RabbitMQ:Host"]!;
        var user = configuration["RabbitMQ:User"]!;
        var pass = configuration["RabbitMQ:Pass"]!;
        var queue = configuration["RabbitMQ:Queue"]!;

        var factory = new ConnectionFactory {
            HostName = host,
            UserName = user,
            Password = pass
        };

        _connection = await factory.CreateConnectionAsync(stoppingToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await _channel.QueueDeclareAsync(
            queue: queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken
        );

        Console.WriteLine("Worker conectado ao RabbitMQ.");
        Console.WriteLine($"Aguardando mensagens da fila: {queue}");
        Console.WriteLine("----------------------------------------");

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (sender, args) => {
            try {
                var body = args.Body.ToArray();

                var json = Encoding.UTF8.GetString(body);

                Console.WriteLine("Pedido recebido da fila:");
                Console.WriteLine(json);
                Console.WriteLine("----------------------------------------");

                await _channel.BasicAckAsync(
                    deliveryTag: args.DeliveryTag,
                    multiple: false,
                    cancellationToken: stoppingToken
                );
            } catch (Exception ex) {
                Console.WriteLine("Erro ao processar mensagem da fila:");
                Console.WriteLine(ex.Message);

                await _channel.BasicNackAsync(
                    deliveryTag: args.DeliveryTag,
                    multiple: false,
                    requeue: true,
                    cancellationToken: stoppingToken
                );
            }
        };

        await _channel.BasicConsumeAsync(
            queue: queue,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken
        );

        while (!stoppingToken.IsCancellationRequested) {
            await Task.Delay(1000, stoppingToken);
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken) {
        Console.WriteLine("Encerrando Worker...");

        if (_channel is not null)
            await _channel.CloseAsync(cancellationToken);

        if (_connection is not null)
            await _connection.CloseAsync(cancellationToken);

        await base.StopAsync(cancellationToken);
    }
}