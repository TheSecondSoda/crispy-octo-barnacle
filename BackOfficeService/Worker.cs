using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace BackOfficeService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker startet at: {time}", DateTimeOffset.Now);

            var factory = new ConnectionFactory() { HostName = "localhost" };

            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(exchange: "tour_exchange", type: ExchangeType.Topic, durable: true);

            await channel.QueueDeclareAsync("office.queue", exclusive: false, autoDelete: false, durable: true);

            await channel.QueueBindAsync(queue: "office.queue", exchange: "tour_exchange", routingKey: "tour.*");

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var routingKey = ea.RoutingKey;
                Console.WriteLine($" [x] Received '{routingKey}':'{message}'");
                return Task.CompletedTask;
            };

            await channel.BasicConsumeAsync("office.queue", autoAck: true, consumer: consumer);

            Console.WriteLine(" Press [enter] to exit.");
            Console.ReadLine();
        }
    }
}
