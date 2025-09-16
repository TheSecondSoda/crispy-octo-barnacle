using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace TourFrontendBlazor.Services
{
    public class RabbitService : IDisposable
    {
        private bool _isDisposed = false;
        private IConnection? _connection;
        private IChannel? _channel;

        private string userName = "guest";
        private string password = "guest";
        private string host = "localhost";
        private int port = 5672;


        private async Task ConnectAsync()
        {
            if (_connection != null && _connection.IsOpen)
            {
                return;
            }

            try
            {
                var rabbitFactory = new ConnectionFactory
                {
                    UserName = userName,
                    Password = password,
                    HostName = host,
                    Port = port,
                };

                _connection = await rabbitFactory.CreateConnectionAsync();
                _channel = await _connection.CreateChannelAsync();

                await _channel.ExchangeDeclareAsync(exchange: "tour_exchange", type: ExchangeType.Topic, durable: true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
                throw;
            }
        }

        public async Task PublishToQueue(string routingKey, object message)
        {
            await ConnectAsync();

            if (_connection == null && !_connection.IsOpen)
            {
                Console.WriteLine("Error accessing channel");
                throw new Exception();
            }

            try
            {
                var messageJson = JsonSerializer.Serialize(message);
                var encodedMessage = Encoding.UTF8.GetBytes(messageJson);

                await _channel.BasicPublishAsync
                    (
                        exchange: "tour_exchange",
                        routingKey: routingKey,
                        body: encodedMessage
                    );

                Console.WriteLine($" [x] Sent '{routingKey}':'{message}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
                throw;
            }
        }

        public void Dispose()
        {
            if (_isDisposed ) return;

            _connection?.CloseAsync();
            _connection?.Dispose();

            _channel?.CloseAsync();
            _channel?.Dispose();

            _isDisposed = true;
        }
    }
}
